package com.bumptech.glide.load.engine.bitmap_recycle;

import defpackage.ya;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ByteArrayAdapter implements ya {
    @Override // defpackage.ya
    public int getElementSizeInBytes() {
        return 1;
    }

    @Override // defpackage.ya
    public String getTag() {
        return "ByteArrayPool";
    }

    @Override // defpackage.ya
    public byte[] newArray(int i) {
        return new byte[i];
    }

    @Override // defpackage.ya
    public int getArrayLength(byte[] bArr) {
        return bArr.length;
    }
}
