package com.google.crypto.tink.signature;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.KeyStatus;
import com.google.crypto.tink.PublicKeyVerify;
import com.google.crypto.tink.internal.KeysetHandleInterface;
import com.google.crypto.tink.internal.LegacyProtoKey;
import com.google.crypto.tink.internal.MonitoringAnnotations;
import com.google.crypto.tink.internal.MonitoringUtil;
import com.google.crypto.tink.internal.MutableMonitoringRegistry;
import com.google.crypto.tink.internal.PrefixMap;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.internal.PrimitiveRegistry;
import com.google.crypto.tink.internal.PrimitiveWrapper;
import com.google.crypto.tink.util.Bytes;
import defpackage.ie1;
import defpackage.je1;
import defpackage.oc1;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class PublicKeyVerifyWrapper implements PrimitiveWrapper<PublicKeyVerify, PublicKeyVerify> {
    public static final PublicKeyVerifyWrapper a = new PublicKeyVerifyWrapper();
    public static final PrimitiveConstructor b = PrimitiveConstructor.create(new oc1(27), LegacyProtoKey.class, PublicKeyVerify.class);

    public static void registerToInternalPrimitiveRegistry(PrimitiveRegistry.Builder builder) throws GeneralSecurityException {
        builder.registerPrimitiveWrapper(a);
    }

    @Override // com.google.crypto.tink.internal.PrimitiveWrapper
    public Class<PublicKeyVerify> getInputPrimitiveClass() {
        return PublicKeyVerify.class;
    }

    @Override // com.google.crypto.tink.internal.PrimitiveWrapper
    public Class<PublicKeyVerify> getPrimitiveClass() {
        return PublicKeyVerify.class;
    }

    @Override // com.google.crypto.tink.internal.PrimitiveWrapper
    public PublicKeyVerify wrap(KeysetHandleInterface keysetHandleInterface, MonitoringAnnotations monitoringAnnotations, PrimitiveWrapper.PrimitiveFactory<PublicKeyVerify> primitiveFactory) throws GeneralSecurityException {
        Bytes outputPrefix;
        PrefixMap.Builder builder = new PrefixMap.Builder();
        for (int i = 0; i < keysetHandleInterface.size(); i++) {
            KeysetHandleInterface.Entry at = keysetHandleInterface.getAt(i);
            if (at.getStatus().equals(KeyStatus.ENABLED)) {
                PublicKeyVerify publicKeyVerify = (PublicKeyVerify) primitiveFactory.c(at);
                Key key = at.getKey();
                if (key instanceof SignaturePublicKey) {
                    outputPrefix = ((SignaturePublicKey) key).getOutputPrefix();
                } else {
                    if (!(key instanceof LegacyProtoKey)) {
                        throw new GeneralSecurityException("Cannot get output prefix for key of class " + key.getClass().getName() + " with parameters " + key.getParameters());
                    }
                    outputPrefix = ((LegacyProtoKey) key).getOutputPrefix();
                }
                builder.put(outputPrefix, new ie1(publicKeyVerify, at.getId()));
            }
        }
        return new je1(builder.build(), !monitoringAnnotations.isEmpty() ? MutableMonitoringRegistry.globalInstance().getMonitoringClient().a() : MonitoringUtil.DO_NOTHING_LOGGER);
    }

    @Override // com.google.crypto.tink.internal.PrimitiveWrapper
    public /* bridge */ /* synthetic */ Object wrap(KeysetHandleInterface keysetHandleInterface, MonitoringAnnotations monitoringAnnotations, PrimitiveWrapper.PrimitiveFactory primitiveFactory) {
        return wrap(keysetHandleInterface, monitoringAnnotations, (PrimitiveWrapper.PrimitiveFactory<PublicKeyVerify>) primitiveFactory);
    }
}
