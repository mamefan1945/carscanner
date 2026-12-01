package com.bumptech.glide.load;

import com.bumptech.glide.util.CachedHashCodeArrayMap;
import defpackage.qv1;
import java.security.MessageDigest;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Options implements Key {
    public final CachedHashCodeArrayMap a = new CachedHashCodeArrayMap();

    @Override // com.bumptech.glide.load.Key
    public final boolean equals(Object obj) {
        if (obj instanceof Options) {
            return this.a.equals(((Options) obj).a);
        }
        return false;
    }

    public <T> T get(Option<T> option) {
        CachedHashCodeArrayMap cachedHashCodeArrayMap = this.a;
        return cachedHashCodeArrayMap.containsKey(option) ? (T) cachedHashCodeArrayMap.get(option) : option.getDefaultValue();
    }

    @Override // com.bumptech.glide.load.Key
    public final int hashCode() {
        return this.a.hashCode();
    }

    public void putAll(Options options) {
        this.a.putAll((qv1) options.a);
    }

    public Options remove(Option<?> option) {
        this.a.remove(option);
        return this;
    }

    public <T> Options set(Option<T> option, T t) {
        this.a.put(option, t);
        return this;
    }

    public final String toString() {
        return "Options{values=" + this.a + '}';
    }

    @Override // com.bumptech.glide.load.Key
    public void updateDiskCacheKey(MessageDigest messageDigest) {
        int i = 0;
        while (true) {
            CachedHashCodeArrayMap cachedHashCodeArrayMap = this.a;
            if (i >= cachedHashCodeArrayMap.c) {
                return;
            }
            updateDiskCacheKey((Option) cachedHashCodeArrayMap.f(i), cachedHashCodeArrayMap.h(i), messageDigest);
            i++;
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    private static <T> void updateDiskCacheKey(Option<T> option, Object obj, MessageDigest messageDigest) {
        option.update(obj, messageDigest);
    }
}
