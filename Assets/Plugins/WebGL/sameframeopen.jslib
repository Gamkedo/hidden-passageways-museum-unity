mergeInto(LibraryManager.library, {
  SameFrameOpen: function (url) {
    window.location.href = url;
  }
});