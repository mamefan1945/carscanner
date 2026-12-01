package com.bumptech.glide.load.model;

import java.nio.ByteBuffer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a implements ByteArrayLoader.Converter {
    @Override // com.bumptech.glide.load.model.ByteArrayLoader.Converter
    public final Object a(byte[] bArr) {
        return ByteBuffer.wrap(bArr);
    }

    @Override // com.bumptech.glide.load.model.ByteArrayLoader.Converter
    public final Class getDataClass() {
        return ByteBuffer.class;
    }
}
