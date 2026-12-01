package com.bumptech.glide.load.engine.bitmap_recycle;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c extends BaseKeyPool {
    public final /* synthetic */ byte b;

    public /* synthetic */ c(byte b) {
        this.b = b;
    }

    public final Poolable a() {
        switch (this.b) {
            case 0:
                return new b(this);
            default:
                return new d(this);
        }
    }
}
