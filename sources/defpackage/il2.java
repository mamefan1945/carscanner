package defpackage;

import android.os.Bundle;
import com.google.android.gms.common.ConnectionResult;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class il2 {
    public Boolean a;
    public boolean b;
    public final /* synthetic */ ne c;
    public final /* synthetic */ ne d;
    public final int zza;
    public final Bundle zzb;

    public il2(ne neVar, int i, Bundle bundle) {
        this.d = neVar;
        Boolean bool = Boolean.TRUE;
        this.c = neVar;
        this.a = bool;
        this.b = false;
        this.zza = i;
        this.zzb = bundle;
    }

    public abstract boolean a();

    public abstract void b(ConnectionResult connectionResult);

    public final void c() {
        d();
        ne neVar = this.c;
        synchronized (neVar.o) {
            neVar.o.remove(this);
        }
    }

    public final void d() {
        synchronized (this) {
            this.a = null;
        }
    }
}
