package com.google.crypto.tink.internal;

import com.google.crypto.tink.Configuration;
import defpackage.hm0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class InternalConfiguration extends Configuration {
    public static InternalConfiguration createFromPrimitiveRegistry(PrimitiveRegistry primitiveRegistry) {
        return new hm0(primitiveRegistry);
    }

    public abstract <P> P wrap(KeysetHandleInterface keysetHandleInterface, MonitoringAnnotations monitoringAnnotations, Class<P> cls);
}
