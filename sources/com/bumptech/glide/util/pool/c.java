package com.bumptech.glide.util.pool;

import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c implements FactoryPools.Resetter {
    @Override // com.bumptech.glide.util.pool.FactoryPools.Resetter
    public final void a(Object obj) {
        ((List) obj).clear();
    }
}
