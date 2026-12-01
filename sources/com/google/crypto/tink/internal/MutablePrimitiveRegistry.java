package com.google.crypto.tink.internal;

import com.google.crypto.tink.Key;
import java.util.concurrent.atomic.AtomicReference;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class MutablePrimitiveRegistry {
    public static MutablePrimitiveRegistry b = new MutablePrimitiveRegistry();
    public final AtomicReference a = new AtomicReference(PrimitiveRegistry.builder().build());

    public static MutablePrimitiveRegistry globalInstance() {
        return b;
    }

    public static void resetGlobalInstanceTestOnly() {
        b = new MutablePrimitiveRegistry();
    }

    public <KeyT extends Key, PrimitiveT> PrimitiveT getPrimitive(KeyT keyt, Class<PrimitiveT> cls) {
        return (PrimitiveT) ((PrimitiveRegistry) this.a.get()).getPrimitive(keyt, cls);
    }

    public synchronized <KeyT extends Key, PrimitiveT> void registerPrimitiveConstructor(PrimitiveConstructor<KeyT, PrimitiveT> primitiveConstructor) {
        this.a.set(PrimitiveRegistry.builder((PrimitiveRegistry) this.a.get()).registerPrimitiveConstructor(primitiveConstructor).build());
    }

    public synchronized <InputPrimitiveT, WrapperPrimitiveT> void registerPrimitiveWrapper(PrimitiveWrapper<InputPrimitiveT, WrapperPrimitiveT> primitiveWrapper) {
        this.a.set(PrimitiveRegistry.builder((PrimitiveRegistry) this.a.get()).registerPrimitiveWrapper(primitiveWrapper).build());
    }

    public <WrapperPrimitiveT> WrapperPrimitiveT wrap(KeysetHandleInterface keysetHandleInterface, MonitoringAnnotations monitoringAnnotations, Class<WrapperPrimitiveT> cls) {
        return (WrapperPrimitiveT) ((PrimitiveRegistry) this.a.get()).wrap(keysetHandleInterface, monitoringAnnotations, cls);
    }
}
