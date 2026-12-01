package defpackage;

import com.google.crypto.tink.internal.MonitoringClient;
import com.google.crypto.tink.jwt.JwtMac;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class yo0 implements JwtMac {
    public final MonitoringClient.Logger a;
    public final MonitoringClient.Logger b;

    public yo0(ArrayList arrayList, MonitoringClient.Logger logger, MonitoringClient.Logger logger2) {
        this.a = logger;
        this.b = logger2;
    }
}
