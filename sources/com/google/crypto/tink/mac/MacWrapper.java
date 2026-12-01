package com.google.crypto.tink.mac;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.KeyStatus;
import com.google.crypto.tink.Mac;
import com.google.crypto.tink.internal.KeysetHandleInterface;
import com.google.crypto.tink.internal.LegacyProtoKey;
import com.google.crypto.tink.internal.MonitoringAnnotations;
import com.google.crypto.tink.internal.MonitoringClient;
import com.google.crypto.tink.internal.MonitoringUtil;
import com.google.crypto.tink.internal.MutableMonitoringRegistry;
import com.google.crypto.tink.internal.PrefixMap;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.internal.PrimitiveRegistry;
import com.google.crypto.tink.internal.PrimitiveWrapper;
import com.google.crypto.tink.util.Bytes;
import defpackage.kq0;
import defpackage.xu0;
import defpackage.yu0;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class MacWrapper implements PrimitiveWrapper<Mac, Mac> {
    public static final MacWrapper a = new MacWrapper();
    public static final PrimitiveConstructor b = PrimitiveConstructor.create(new kq0((byte) 15), LegacyProtoKey.class, Mac.class);

    public static void registerToInternalPrimitiveRegistry(PrimitiveRegistry.Builder builder) throws GeneralSecurityException {
        builder.registerPrimitiveWrapper(a);
    }

    @Override // com.google.crypto.tink.internal.PrimitiveWrapper
    public Class<Mac> getInputPrimitiveClass() {
        return Mac.class;
    }

    @Override // com.google.crypto.tink.internal.PrimitiveWrapper
    public Class<Mac> getPrimitiveClass() {
        return Mac.class;
    }

    @Override // com.google.crypto.tink.internal.PrimitiveWrapper
    public Mac wrap(KeysetHandleInterface keysetHandleInterface, MonitoringAnnotations monitoringAnnotations, PrimitiveWrapper.PrimitiveFactory<Mac> primitiveFactory) throws GeneralSecurityException {
        MonitoringClient.Logger loggerA;
        MonitoringClient.Logger loggerA2;
        Bytes outputPrefix;
        PrefixMap.Builder builder = new PrefixMap.Builder();
        for (int i = 0; i < keysetHandleInterface.size(); i++) {
            KeysetHandleInterface.Entry at = keysetHandleInterface.getAt(i);
            if (at.getStatus().equals(KeyStatus.ENABLED)) {
                Mac mac = (Mac) primitiveFactory.c(at);
                Key key = at.getKey();
                if (key instanceof MacKey) {
                    outputPrefix = ((MacKey) key).getOutputPrefix();
                } else {
                    if (!(key instanceof LegacyProtoKey)) {
                        throw new GeneralSecurityException("Cannot get output prefix for key of class " + key.getClass().getName() + " with parameters " + key.getParameters());
                    }
                    outputPrefix = ((LegacyProtoKey) key).getOutputPrefix();
                }
                builder.put(outputPrefix, new xu0(mac, at.getId()));
            }
        }
        if (monitoringAnnotations.isEmpty()) {
            loggerA = MonitoringUtil.DO_NOTHING_LOGGER;
            loggerA2 = loggerA;
        } else {
            MonitoringClient monitoringClient = MutableMonitoringRegistry.globalInstance().getMonitoringClient();
            loggerA = monitoringClient.a();
            loggerA2 = monitoringClient.a();
        }
        return new yu0(new xu0((Mac) primitiveFactory.c(keysetHandleInterface.getPrimary()), keysetHandleInterface.getPrimary().getId()), builder.build(), loggerA, loggerA2);
    }

    @Override // com.google.crypto.tink.internal.PrimitiveWrapper
    public /* bridge */ /* synthetic */ Object wrap(KeysetHandleInterface keysetHandleInterface, MonitoringAnnotations monitoringAnnotations, PrimitiveWrapper.PrimitiveFactory primitiveFactory) {
        return wrap(keysetHandleInterface, monitoringAnnotations, (PrimitiveWrapper.PrimitiveFactory<Mac>) primitiveFactory);
    }
}
