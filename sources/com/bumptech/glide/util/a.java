package com.bumptech.glide.util;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a implements GlideSuppliers.GlideSupplier {
    public volatile Object a;
    public final /* synthetic */ GlideSuppliers.GlideSupplier b;

    public a(GlideSuppliers.GlideSupplier glideSupplier) {
        this.b = glideSupplier;
    }

    @Override // com.bumptech.glide.util.GlideSuppliers.GlideSupplier
    public final Object get() {
        if (this.a == null) {
            synchronized (this) {
                try {
                    if (this.a == null) {
                        this.a = Preconditions.checkNotNull(this.b.get());
                    }
                } catch (Throwable th) {
                    throw th;
                }
            }
        }
        return this.a;
    }
}
