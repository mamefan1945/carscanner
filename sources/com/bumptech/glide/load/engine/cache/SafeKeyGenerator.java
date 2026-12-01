package com.bumptech.glide.load.engine.cache;

import com.bumptech.glide.load.Key;
import com.bumptech.glide.util.LruCache;
import com.bumptech.glide.util.Preconditions;
import com.bumptech.glide.util.Util;
import com.bumptech.glide.util.pool.FactoryPools;
import defpackage.fc1;
import defpackage.wp1;
import defpackage.xp1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class SafeKeyGenerator {
    public final LruCache a = new LruCache(1000);
    public final fc1 b = FactoryPools.threadSafe(10, new wp1());

    public String getSafeKey(Key key) {
        String str;
        synchronized (this.a) {
            str = (String) this.a.get(key);
        }
        if (str == null) {
            fc1 fc1Var = this.b;
            xp1 xp1Var = (xp1) Preconditions.checkNotNull(fc1Var.b());
            try {
                key.updateDiskCacheKey(xp1Var.a);
                String strSha256BytesToHex = Util.sha256BytesToHex(xp1Var.a.digest());
                fc1Var.a(xp1Var);
                str = strSha256BytesToHex;
            } catch (Throwable th) {
                fc1Var.a(xp1Var);
                throw th;
            }
        }
        synchronized (this.a) {
            this.a.put(key, str);
        }
        return str;
    }
}
