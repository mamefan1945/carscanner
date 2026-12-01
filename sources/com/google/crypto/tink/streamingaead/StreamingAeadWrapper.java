package com.google.crypto.tink.streamingaead;

import com.google.crypto.tink.KeyStatus;
import com.google.crypto.tink.StreamingAead;
import com.google.crypto.tink.internal.KeysetHandleInterface;
import com.google.crypto.tink.internal.LegacyProtoKey;
import com.google.crypto.tink.internal.MonitoringAnnotations;
import com.google.crypto.tink.internal.MutablePrimitiveRegistry;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.internal.PrimitiveRegistry;
import com.google.crypto.tink.internal.PrimitiveWrapper;
import defpackage.jy1;
import defpackage.my1;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class StreamingAeadWrapper implements PrimitiveWrapper<StreamingAead, StreamingAead> {
    public static final StreamingAeadWrapper a = new StreamingAeadWrapper();
    public static final PrimitiveConstructor b = PrimitiveConstructor.create(new my1((byte) 0), LegacyProtoKey.class, StreamingAead.class);

    public static void register() {
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveWrapper(a);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(b);
    }

    public static void registerToInternalPrimitiveRegistry(PrimitiveRegistry.Builder builder) throws GeneralSecurityException {
        builder.registerPrimitiveWrapper(a);
    }

    @Override // com.google.crypto.tink.internal.PrimitiveWrapper
    public Class<StreamingAead> getInputPrimitiveClass() {
        return StreamingAead.class;
    }

    @Override // com.google.crypto.tink.internal.PrimitiveWrapper
    public Class<StreamingAead> getPrimitiveClass() {
        return StreamingAead.class;
    }

    @Override // com.google.crypto.tink.internal.PrimitiveWrapper
    public StreamingAead wrap(KeysetHandleInterface keysetHandleInterface, MonitoringAnnotations monitoringAnnotations, PrimitiveWrapper.PrimitiveFactory<StreamingAead> primitiveFactory) throws GeneralSecurityException {
        ArrayList arrayList = new ArrayList();
        for (int i = 0; i < keysetHandleInterface.size(); i++) {
            KeysetHandleInterface.Entry at = keysetHandleInterface.getAt(i);
            if (at.getStatus().equals(KeyStatus.ENABLED)) {
                arrayList.add((StreamingAead) primitiveFactory.c(at));
            }
        }
        KeysetHandleInterface.Entry primary = keysetHandleInterface.getPrimary();
        if (primary == null) {
            p5.j("No primary set");
            return null;
        }
        StreamingAead streamingAead = (StreamingAead) primitiveFactory.c(primary);
        if (streamingAead != null) {
            return new jy1(arrayList, streamingAead);
        }
        p5.j("No primary set");
        return null;
    }

    @Override // com.google.crypto.tink.internal.PrimitiveWrapper
    public /* bridge */ /* synthetic */ Object wrap(KeysetHandleInterface keysetHandleInterface, MonitoringAnnotations monitoringAnnotations, PrimitiveWrapper.PrimitiveFactory primitiveFactory) {
        return wrap(keysetHandleInterface, monitoringAnnotations, (PrimitiveWrapper.PrimitiveFactory<StreamingAead>) primitiveFactory);
    }
}
