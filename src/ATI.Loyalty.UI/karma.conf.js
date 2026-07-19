// Karma configuration file, see link for more information
// https://karma-runner.github.io/1.0/config/configuration-file.html

module.exports = function (config) {
  config.set({
    basePath: '',
    frameworks: ['jasmine', '@angular-devkit/build-angular'],
    plugins: [
      require('karma-jasmine'),
      require('karma-chrome-launcher'),
      require('karma-jasmine-html-reporter'),
      require('karma-coverage-istanbul-reporter'),
      require('karma-coverage'),
      require('karma-junit-reporter'),
      require('@angular-devkit/build-angular/plugins/karma')
    ],
    client: {
      clearContext: false // leave Jasmine Spec Runner output visible in browser
    },
    coverageIstanbulReporter: {
      reports: [ 'html', 'lcovonly'],
      fixWebpackSourcePaths: true,
      thresholds: {
        statements: 85,
        lines: 60,
        branches: 60,
        functions: 60
      }
    },
    coverageReporter: {
      type : 'cobertura',
      dir : 'coverage/',
      file : 'cobertura-coverage.xml'
    },
    reporters: ['progress', 'kjhtml', 'junit', 'coverage-istanbul'],
    junitReporter: {
      outputDir: "testResults",
      outputFile: "test-results.xml"
    },
    port: 9876,
    colors: true,
    logLevel: config.LOG_INFO,
    autoWatch: true,
    browsers: ['Chrome'],
    singleRun: true,
    restartOnFileChange: true
  });
};
