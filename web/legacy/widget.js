function Widget(name) {
  this.name = name;
}

Widget.prototype.render = function () {
  return this.label();
};

Widget.prototype.label = function () {
  return "[" + this.name + "]";
};

var util = require("./util");

(function boot() {
  var w = new Widget("x");
  w.render();
  util.shout("ready");
})();

module.exports = { Widget: Widget };
