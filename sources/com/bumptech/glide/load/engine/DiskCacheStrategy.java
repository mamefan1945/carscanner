package com.bumptech.glide.load.engine;

import com.bumptech.glide.load.DataSource;
import com.bumptech.glide.load.EncodeStrategy;
import defpackage.iz;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class DiskCacheStrategy {
    public static final DiskCacheStrategy ALL = new iz((byte) 0);
    public static final DiskCacheStrategy NONE = new iz((byte) 1);
    public static final DiskCacheStrategy DATA = new iz((byte) 2);
    public static final DiskCacheStrategy RESOURCE = new iz((byte) 3);
    public static final DiskCacheStrategy AUTOMATIC = new iz((byte) 4);

    public abstract boolean decodeCachedData();

    public abstract boolean decodeCachedResource();

    public abstract boolean isDataCacheable(DataSource dataSource);

    public abstract boolean isResourceCacheable(boolean z, DataSource dataSource, EncodeStrategy encodeStrategy);
}
