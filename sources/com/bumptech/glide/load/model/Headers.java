package com.bumptech.glide.load.model;

import defpackage.vh0;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public interface Headers {

    @Deprecated
    public static final Headers NONE = new vh0();
    public static final Headers DEFAULT = new LazyHeaders.Builder().build();

    Map getHeaders();
}
