package com.bumptech.glide.load.resource.bytes;

import com.bumptech.glide.load.engine.Resource;
import com.bumptech.glide.util.Preconditions;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class BytesResource implements Resource<byte[]> {
    public final byte[] a;

    public BytesResource(byte[] bArr) {
        this.a = (byte[]) Preconditions.checkNotNull(bArr);
    }

    @Override // com.bumptech.glide.load.engine.Resource
    public Class<byte[]> getResourceClass() {
        return byte[].class;
    }

    @Override // com.bumptech.glide.load.engine.Resource
    public int getSize() {
        return this.a.length;
    }

    @Override // com.bumptech.glide.load.engine.Resource
    public byte[] get() {
        return this.a;
    }

    @Override // com.bumptech.glide.load.engine.Resource
    public void recycle() {
    }
}
