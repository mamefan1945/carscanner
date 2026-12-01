package com.google.crypto.tink.internal;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public interface PrimitiveWrapper<B, P> {

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface PrimitiveFactory<B> {
        Object c(KeysetHandleInterface.Entry entry);
    }

    Class getInputPrimitiveClass();

    Class getPrimitiveClass();

    Object wrap(KeysetHandleInterface keysetHandleInterface, MonitoringAnnotations monitoringAnnotations, PrimitiveFactory primitiveFactory);
}
