package com.bumptech.glide.load;

import com.bumptech.glide.load.engine.Resource;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public interface ResourceDecoder<T, Z> {
    Resource decode(Object obj, int i, int i2, Options options);

    boolean handles(Object obj, Options options);
}
