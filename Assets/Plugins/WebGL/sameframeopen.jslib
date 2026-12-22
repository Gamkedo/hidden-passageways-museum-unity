mergeInto(LibraryManager.library, {
  SameFrameOpen: function () {
    window.location.href = "../index.html?v="+Date.now();
  }
});