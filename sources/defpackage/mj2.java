package defpackage;

import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.internal.zabk;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class mj2 implements Runnable {
    public final /* synthetic */ k11 a;

    public mj2(k11 k11Var) {
        this.a = k11Var;
    }

    @Override // java.lang.Runnable
    public final void run() {
        Api.Client client = ((zabk) this.a.b).b;
        client.disconnect(client.getClass().getName().concat(" disconnecting because it was signed out."));
    }
}
