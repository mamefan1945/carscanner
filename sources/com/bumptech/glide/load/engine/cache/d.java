package com.bumptech.glide.load.engine.cache;

import android.content.Context;
import java.io.File;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d implements DiskLruCacheFactory.CacheDirectoryGetter {
    public final /* synthetic */ Context a;
    public final /* synthetic */ String b;

    public d(Context context, String str) {
        this.a = context;
        this.b = str;
    }

    @Override // com.bumptech.glide.load.engine.cache.DiskLruCacheFactory.CacheDirectoryGetter
    public final File a() {
        File externalCacheDir;
        Context context = this.a;
        File cacheDir = context.getCacheDir();
        String str = this.b;
        if (cacheDir == null) {
            cacheDir = null;
        } else if (str != null) {
            cacheDir = new File(cacheDir, str);
        }
        if ((cacheDir == null || !cacheDir.exists()) && (externalCacheDir = context.getExternalCacheDir()) != null && externalCacheDir.canWrite()) {
            return str != null ? new File(externalCacheDir, str) : externalCacheDir;
        }
        return cacheDir;
    }
}
