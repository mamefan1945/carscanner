package defpackage;

import com.google.crypto.tink.internal.KeysetHandleInterface;
import com.google.crypto.tink.internal.MonitoringAnnotations;
import com.google.crypto.tink.internal.MonitoringClient;
import com.google.crypto.tink.internal.MonitoringUtil;
import com.google.crypto.tink.internal.MutableMonitoringRegistry;
import com.google.crypto.tink.jwt.JwtPublicKeySign;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ap0 implements JwtPublicKeySign {
    public final JwtPublicKeySign a;
    public final MonitoringClient.Logger b;

    public ap0(KeysetHandleInterface keysetHandleInterface, MonitoringAnnotations monitoringAnnotations, nj njVar) {
        this.a = (JwtPublicKeySign) njVar.c(keysetHandleInterface.getPrimary());
        keysetHandleInterface.getPrimary().getId();
        if (monitoringAnnotations.isEmpty()) {
            this.b = MonitoringUtil.DO_NOTHING_LOGGER;
        } else {
            this.b = MutableMonitoringRegistry.globalInstance().getMonitoringClient().a();
        }
    }
}
