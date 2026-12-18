mergeInto(LibraryManager.library, {
  HasPointerLock: function () {
    return document.pointerLockElement ? 1 : 0;
  },
});
