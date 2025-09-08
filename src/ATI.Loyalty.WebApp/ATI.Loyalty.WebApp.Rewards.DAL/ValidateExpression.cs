using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.CodeDom.Compiler;
using System.Reflection;
using Microsoft.CSharp;
using System.Data;
using System.Text.RegularExpressions;

namespace ATI.Loyalty.Rewards.DAL
{
    public class ValidationResult
    {
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="ValidationResult"/> is error.
        /// </summary>
        /// <value>
        ///   <c>true</c> if error; otherwise, <c>false</c>.
        /// </value>
        public bool Error { get; set; }

        /// <summary>
        /// Gets or sets the error message.
        /// </summary>
        /// <value>
        /// The error message.
        /// </value>
        public string ErrorMessage { get; set; }
    }

    public class ValidateExpression
    {
        /// <summary>
        /// Evaluates the bool expression.
        /// </summary>
        /// <param name="boolExpression">The bool expression.</param>
        /// <param name="isPostExpression">if set to <c>true</c> [is post expression].</param>
        /// <returns></returns>
        public static ValidationResult EvaluateBoolExpression(string boolExpression, bool isPostExpression)
        {
            try
            {
                var varList = new RulesDAL().GetVariablesForValidation();

                foreach (var variable in varList)
                {
                    string replacement = "";

                    string prepend = "";
                    if (!String.IsNullOrEmpty(variable.Prepend.Trim()))
                    {
                        prepend = variable.Prepend + @"\s+";
                    }

                    Regex regex = new Regex(prepend + variable.VariableName);

                    if (variable.FunctionFlag)
                    {
                        switch (variable.DataType)
                        {
                            case "I":
                                replacement = "ValidateFunction<int>";
                                break;
                            case "L":
                                replacement = "ValidateFunction<long>";
                                break;
                            case "D":
                                replacement = "ValidateFunction<int>";
                                break;
                            case "B":
                                replacement = "ValidateFunction<bool>";
                                break;
                            case "T":
                                replacement = "ValidateFunction<long>";
                                break;
                            case "E":
                                replacement = "ValidateFunction<long>";
                                break;
                            case "S":
                                replacement = "ValidateString";
                                break;
                        }
                    }
                    else
                    {
                        switch (variable.DataType)
                        {
                            case "S":
                                replacement = "\"" + new String('A', variable.DataLength) + "\"";
                                break;
                            case "I":
                                replacement = "0";
                                break;
                            case "L":
                                replacement = "0L";
                                break;
                            case "D":
                                replacement = "0.0";
                                break;
                            case "B":
                                replacement = "false";
                                break;
                            case "T":
                                replacement = "99991231000000";
                                break;
                            case "E":
                                replacement = "235959";
                                break;
                            case "V":
                                replacement = "(true)";
                                break;
                        }
                    }

                    boolExpression = regex.Replace(boolExpression, replacement);
                }

                //If this is a Post Expression, addtional text processing is needed to remove "Execute" and transform carriage returns.
                if (isPostExpression)
                {
                    string[] lines = Regex.Split(boolExpression, ";", RegexOptions.None);

                    if (lines.Any(line => line.Count(x => x == '(') != line.Count(x => x == ')')))
                    {
                        return new ValidationResult { Error = true, ErrorMessage = "Incorrect Parentheses." };
                    }

                    List<string> acceptedLines = new List<string>();

                    //Wrap each line in parentheses, add a leading "&&" to each line after the first.
                    int index = 0;
                    for (index = 0; index < lines.Length; index++)
                    {
                        if (!String.IsNullOrEmpty(lines[index].Trim())) //Ignore empty lines
                        {
                            acceptedLines.Add("(" + lines[index] + ")");
                        }
                    }

                    //Join the lines back together
                    boolExpression = String.Join(" && ", acceptedLines.ToArray());
                }

                StringBuilder sError = new StringBuilder();
                StringBuilder sExp = new StringBuilder(boolExpression);

                sExp.Replace("\n\r", " ");
                sExp.Replace("\n", " ");
                sExp.Replace("<=", "<lteq>");
                sExp.Replace(">=", "<gteq>");
                sExp.Replace("=", "==");
                sExp.Replace("<lteq>", "<=");
                sExp.Replace("<gteq>", ">=");

                sExp.Replace("AND", "&&");
                sExp.Replace("OR", "||");
                sExp.Replace("NOT", "!");
                sExp.Replace("'", "\"");
                string expression = sExp.ToString();

                if (expression.Contains("ValidateFunction"))
                {

                }
                if (expression.IndexOf("Execute", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    expression = expression.Substring(0, expression.IndexOf("Execute", StringComparison.OrdinalIgnoreCase));
                }
                CSharpCodeProvider cSharpProvider = new CSharpCodeProvider();

#pragma warning disable 618
                ICodeCompiler comp = cSharpProvider.CreateCompiler();
#pragma warning restore 618

                CompilerParameters cp = new CompilerParameters();
                cp.ReferencedAssemblies.Add("system.dll");

                cp.GenerateExecutable = false;
                cp.GenerateInMemory = true;

                StringBuilder buf = new StringBuilder(200);
                buf.Append("\r\nusing System;						");
                buf.Append("\r\nnamespace Engine					");
                buf.Append("\r\n{									");
                buf.Append("\r\n\tpublic class BoolEvaluator");
                buf.Append("\r\n\t{								");
                buf.Append("\r\n\t\tpublic bool EvaluateBool()	");
                buf.Append("\r\n\t\t{							");
                buf.Append("\r\n\t\t\tif ( " + expression + " ) ");
                buf.Append("\r\n\t\t\t\t\treturn true;	");
                buf.Append("\r\n\t\t\telse					");
                buf.Append("\r\n\t\t\t\t\treturn false;	");
                buf.Append("\r\n\t\t}							");

                buf.Append("\r\n\t\tpublic  T ValidateFunction<T>()");
                buf.Append("\r\n\t\twhere T: struct");
                buf.Append("\r\n\t\t{");
                buf.Append("\r\n\t\t\treturn new T();");
                buf.Append("\r\n\t}");

                buf.Append("\r\n\t\tpublic  T ValidateFunction<T>(object para1)");
                buf.Append("\r\n\t\twhere T: struct");
                buf.Append("\r\n\t\t{");
                buf.Append("\r\n\t\t\treturn new T();");
                buf.Append("\r\n\t}");

                buf.Append("\r\n\t\tpublic  T ValidateFunction<T>(object para1, object para2)");
                buf.Append("\r\n\t\twhere T: struct");
                buf.Append("\r\n\t\t{");
                buf.Append("\r\n\t\t\treturn new T();");
                buf.Append("\r\n\t}");

                buf.Append("\r\n\t\tpublic  T ValidateFunction<T>(object para1, object para2, object para3)");
                buf.Append("\r\n\t\twhere T: struct");
                buf.Append("\r\n\t\t{");
                buf.Append("\r\n\t\t\treturn new T();");
                buf.Append("\r\n\t}");

                buf.Append("\r\n\t\tpublic  T ValidateFunction<T>(object para1, object para2, object para3, object para4)");
                buf.Append("\r\n\t\twhere T: struct");
                buf.Append("\r\n\t\t{");
                buf.Append("\r\n\t\t\treturn new T();");
                buf.Append("\r\n\t}");

                buf.Append("\r\n\t\tpublic  T ValidateFunction<T>(object para1, object para2, object para3, object para4, object para5)");
                buf.Append("\r\n\t\twhere T: struct");
                buf.Append("\r\n\t\t{");
                buf.Append("\r\n\t\t\treturn new T();");
                buf.Append("\r\n\t}");

                buf.Append("\r\n\t\tpublic  T ValidateFunction<T>(object para1, object para2, object para3, object para4, object para5, object para6)");
                buf.Append("\r\n\t\twhere T: struct");
                buf.Append("\r\n\t\t{");
                buf.Append("\r\n\t\t\treturn new T();");
                buf.Append("\r\n\t}");

                buf.Append("\r\n\t\tpublic  T ValidateFunction<T>(object para1, object para2, object para3, object para4, object para5, object para6, object para7)");
                buf.Append("\r\n\t\twhere T: struct");
                buf.Append("\r\n\t\t{");
                buf.Append("\r\n\t\t\treturn new T();");
                buf.Append("\r\n\t}");

                buf.Append("\r\n\t\tpublic  T ValidateFunction<T>(object para1, object para2, object para3, object para4, object para5, object para6, object para7, object para8)");
                buf.Append("\r\n\t\twhere T: struct");
                buf.Append("\r\n\t\t{");
                buf.Append("\r\n\t\t\treturn new T();");
                buf.Append("\r\n\t}");

                buf.Append("\r\n\t\tpublic  T ValidateFunction<T>(object para1, object para2, object para3, object para4, object para5, object para6, object para7, object para8, object para9)");
                buf.Append("\r\n\t\twhere T: struct");
                buf.Append("\r\n\t\t{");
                buf.Append("\r\n\t\t\treturn new T();");
                buf.Append("\r\n\t}");

                buf.Append("\r\n\t\tpublic  T ValidateFunction<T>(object para1, object para2, object para3, object para4, object para5, object para6, object para7, object para8, object para9, object para10)");
                buf.Append("\r\n\t\twhere T: struct");
                buf.Append("\r\n\t\t{");
                buf.Append("\r\n\t\t\treturn new T();");
                buf.Append("\r\n\t}");

                buf.Append("\r\n\t\tpublic string ValidateString(object para1) { return string.Empty; }");
                buf.Append("\r\n\t\tpublic string ValidateString(object para1, object para2) { return string.Empty; }");
                buf.Append("\r\n\t\tpublic string ValidateString(object para1, object para2, object para3) { return string.Empty; }");
                buf.Append("\r\n\t\tpublic string ValidateString(object para1, object para2, object para3, object para4) { return string.Empty; }");
                buf.Append("\r\n\t\tpublic string ValidateString(object para1, object para2, object para3, object para4, object para5) { return string.Empty; }");
                buf.Append("\r\n\t\tpublic string ValidateString(object para1, object para2, object para3, object para4, object para5, object para6) { return string.Empty; }");
                buf.Append("\r\n\t\tpublic string ValidateString(object para1, object para2, object para3, object para4, object para5, object para6, object para7) { return string.Empty; }");
                buf.Append("\r\n\t\tpublic string ValidateString(object para1, object para2, object para3, object para4, object para5, object para6, object para7, object para8) { return string.Empty; }");
                buf.Append("\r\n\t\tpublic string ValidateString(object para1, object para2, object para3, object para4, object para5, object para6, object para7, object para8, object para9) { return string.Empty; }");
                buf.Append("\r\n\t\tpublic string ValidateString(object para1, object para2, object para3, object para4, object para5, object para6, object para7, object para8, object para9, object para10) { return string.Empty; }");


                buf.Append("\r\n\t}								");
                buf.Append("\r\n}\r\n									");

                //log.Debug("Code:\r\n" + buf.ToString());

                CompilerResults cr = comp.CompileAssemblyFromSource(cp, buf.ToString());
                foreach (System.CodeDom.Compiler.CompilerError ce in cr.Errors)
                {
                    if (sError.Length > 0)
                        sError.Append("<br />");
                    sError.Append(ce.ErrorText);
                }
                //    log.Error("Compiler Error : " + ce.ErrorText);

                if (cr.Errors.Count > 0)
                    return new ValidationResult { Error = true, ErrorMessage = sError.ToString() };
                //    throw new DroException("Bool Expression contains error");

                if (cr.CompiledAssembly != null)
                {
                    Assembly a = cr.CompiledAssembly;
                    Object o = a.CreateInstance("Engine.BoolEvaluator");
                    Type type = o.GetType();
                    MethodInfo mi = type.GetMethod("EvaluateBool");
                    bool x = (bool)mi.Invoke(o, null);

                }
                else
                {
                    //throw new DroException("Bool Expression Assembly Generation error : " + boolExpression);
                }

            }
            catch (Exception ex)
            {
                string errorMsg = "";
                if (ex.InnerException != null)
                    errorMsg += "Internal Exception : " + ex.InnerException.Message + ", Stack : " + ex.InnerException.StackTrace + "\r\n";
                return new ValidationResult { Error = true, ErrorMessage = ex.Message };
            }
            return new ValidationResult { Error = false, ErrorMessage = "Validation Successful" };
        }

    }
}
