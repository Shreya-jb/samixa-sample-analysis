var util = require("./util");
var Widget = require("./widget").Widget;

function start() {
  util.shout("go");
  var w = new Widget("y");
  return w.render();
}

function localOnly() {
  return start();
}

(function iife() {
  localOnly();
})();

module.exports = { start: start };
