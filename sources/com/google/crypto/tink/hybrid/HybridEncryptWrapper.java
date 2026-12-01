package com.google.crypto.tink.hybrid;

import com.google.crypto.tink.HybridEncrypt;
import com.google.crypto.tink.internal.KeysetHandleInterface;
import com.google.crypto.tink.internal.LegacyProtoKey;
import com.google.crypto.tink.internal.MonitoringAnnotations;
import com.google.crypto.tink.internal.MonitoringClient;
import com.google.crypto.tink.internal.MonitoringUtil;
import com.google.crypto.tink.internal.MutableMonitoringRegistry;
import com.google.crypto.tink.internal.MutablePrimitiveRegistry;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.internal.PrimitiveRegistry;
import com.google.crypto.tink.internal.PrimitiveWrapper;
import defpackage.gi0;
import defpackage.hj0;
import defpackage.ij0;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class HybridEncryptWrapper implements PrimitiveWrapper<HybridEncrypt, HybridEncrypt> {
    public static final HybridEncryptWrapper a = new HybridEncryptWrapper();
    public static final PrimitiveConstructor b = PrimitiveConstructor.create(new gi0(20), LegacyProtoKey.class, HybridEncrypt.class);

    public static void register() {
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveWrapper(a);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(b);
    }

    public static void registerToInternalPrimitiveRegistry(PrimitiveRegistry.Builder builder) throws GeneralSecurityException {
        builder.registerPrimitiveWrapper(a);
    }

    @Override // com.google.crypto.tink.internal.PrimitiveWrapper
    public Class<HybridEncrypt> getInputPrimitiveClass() {
        return HybridEncrypt.class;
    }

    @Override // com.google.crypto.tink.internal.PrimitiveWrapper
    public Class<HybridEncrypt> getPrimitiveClass() {
        return HybridEncrypt.class;
    }

    @Override // com.google.crypto.tink.internal.PrimitiveWrapper
    public HybridEncrypt wrap(KeysetHandleInterface keysetHandleInterface, MonitoringAnnotations monitoringAnnotations, PrimitiveWrapper.PrimitiveFactory<HybridEncrypt> primitiveFactory) {
        MonitoringClient.Logger loggerA = !monitoringAnnotations.isEmpty() ? MutableMonitoringRegistry.globalInstance().getMonitoringClient().a() : MonitoringUtil.DO_NOTHING_LOGGER;
        KeysetHandleInterface.Entry primary = keysetHandleInterface.getPrimary();
        return new ij0(new hj0((HybridEncrypt) primitiveFactory.c(primary), primary.getId()), loggerA);
    }

    @Override // com.google.crypto.tink.internal.PrimitiveWrapper
    public /* bridge */ /* synthetic */ Object wrap(KeysetHandleInterface keysetHandleInterface, MonitoringAnnotations monitoringAnnotations, PrimitiveWrapper.PrimitiveFactory primitiveFactory) {
        return wrap(keysetHandleInterface, monitoringAnnotations, (PrimitiveWrapper.PrimitiveFactory<HybridEncrypt>) primitiveFactory);
    }
}
