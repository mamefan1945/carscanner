package com.bumptech.glide.load.model;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public interface ModelLoaderFactory<T, Y> {
    ModelLoader build(MultiModelLoaderFactory multiModelLoaderFactory);

    void teardown();
}
