package com.bumptech.glide.load.engine.cache;

import java.io.File;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a implements DiskLruCacheFactory.CacheDirectoryGetter {
    public final /* synthetic */ String a;

    public a(String str) {
        this.a = str;
    }

    @Override // com.bumptech.glide.load.engine.cache.DiskLruCacheFactory.CacheDirectoryGetter
    public final File a() {
        return new File(this.a);
    }
}
