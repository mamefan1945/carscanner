package com.bumptech.glide.load.engine.bitmap_recycle;

import defpackage.ya;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class IntegerArrayAdapter implements ya {
    @Override // defpackage.ya
    public int getElementSizeInBytes() {
        return 4;
    }

    @Override // defpackage.ya
    public String getTag() {
        return "IntegerArrayPool";
    }

    @Override // defpackage.ya
    public int[] newArray(int i) {
        return new int[i];
    }

    @Override // defpackage.ya
    public int getArrayLength(int[] iArr) {
        return iArr.length;
    }
}
