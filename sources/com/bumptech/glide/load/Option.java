package com.bumptech.glide.load;

import com.bumptech.glide.util.Preconditions;
import defpackage.b2;
import java.security.MessageDigest;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Option<T> {
    public static final b e = new b();
    public final Object a;
    public final CacheKeyUpdater b;
    public final String c;
    public volatile byte[] d;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface CacheKeyUpdater<T> {
        void a(byte[] bArr, Object obj, MessageDigest messageDigest);
    }

    public Option(String str, Object obj, CacheKeyUpdater cacheKeyUpdater) {
        this.c = Preconditions.checkNotEmpty(str);
        this.a = obj;
        this.b = (CacheKeyUpdater) Preconditions.checkNotNull(cacheKeyUpdater);
    }

    public static <T> Option<T> disk(String str, CacheKeyUpdater<T> cacheKeyUpdater) {
        return new Option<>(str, null, cacheKeyUpdater);
    }

    public static <T> Option<T> memory(String str) {
        return new Option<>(str, null, e);
    }

    public final boolean equals(Object obj) {
        if (obj instanceof Option) {
            return this.c.equals(((Option) obj).c);
        }
        return false;
    }

    public T getDefaultValue() {
        return (T) this.a;
    }

    public final int hashCode() {
        return this.c.hashCode();
    }

    public final String toString() {
        return b2.s(new StringBuilder("Option{key='"), this.c, "'}");
    }

    public void update(T t, MessageDigest messageDigest) {
        CacheKeyUpdater cacheKeyUpdater = this.b;
        if (this.d == null) {
            this.d = this.c.getBytes(Key.CHARSET);
        }
        cacheKeyUpdater.a(this.d, t, messageDigest);
    }

    public static <T> Option<T> disk(String str, T t, CacheKeyUpdater<T> cacheKeyUpdater) {
        return new Option<>(str, t, cacheKeyUpdater);
    }

    public static <T> Option<T> memory(String str, T t) {
        return new Option<>(str, t, e);
    }
}
