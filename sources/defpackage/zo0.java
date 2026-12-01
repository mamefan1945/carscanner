package defpackage;

import com.google.crypto.tink.KeyStatus;
import com.google.crypto.tink.internal.KeysetHandleInterface;
import com.google.crypto.tink.internal.MonitoringAnnotations;
import com.google.crypto.tink.internal.MonitoringClient;
import com.google.crypto.tink.internal.MonitoringUtil;
import com.google.crypto.tink.internal.MutableMonitoringRegistry;
import com.google.crypto.tink.internal.PrimitiveWrapper;
import com.google.crypto.tink.jwt.JwtMac;
import java.security.GeneralSecurityException;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zo0 implements PrimitiveWrapper {
    public static final zo0 a = new zo0();

    @Override // com.google.crypto.tink.internal.PrimitiveWrapper
    public final Class getInputPrimitiveClass() {
        return JwtMac.class;
    }

    @Override // com.google.crypto.tink.internal.PrimitiveWrapper
    public final Class getPrimitiveClass() {
        return JwtMac.class;
    }

    @Override // com.google.crypto.tink.internal.PrimitiveWrapper
    public final Object wrap(KeysetHandleInterface keysetHandleInterface, MonitoringAnnotations monitoringAnnotations, PrimitiveWrapper.PrimitiveFactory primitiveFactory) throws GeneralSecurityException {
        MonitoringClient.Logger loggerA;
        MonitoringClient.Logger loggerA2;
        if (keysetHandleInterface.getPrimary() == null) {
            p5.j("Primitive set has no primary.");
            return null;
        }
        ArrayList arrayList = new ArrayList(keysetHandleInterface.size());
        for (int i = 0; i < keysetHandleInterface.size(); i++) {
            KeysetHandleInterface.Entry at = keysetHandleInterface.getAt(i);
            if (at.getStatus().equals(KeyStatus.ENABLED)) {
                JwtMac jwtMac = (JwtMac) ((nj) primitiveFactory).c(at);
                at.getId();
                arrayList.add(new gv0((Object) jwtMac, (byte) 22));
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
        keysetHandleInterface.getPrimary().getId();
        return new yo0(arrayList, loggerA, loggerA2);
    }
}
