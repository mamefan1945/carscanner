package com.bumptech.glide.load.engine;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public interface Resource<Z> {
    Object get();

    Class getResourceClass();

    int getSize();

    void recycle();
}
