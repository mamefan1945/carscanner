package defpackage;

import android.os.Bundle;
import android.os.IBinder;
import android.os.IInterface;
import android.os.RemoteException;
import android.util.Log;
import com.google.android.gms.common.ConnectionResult;
import com.google.android.gms.common.api.internal.ConnectionCallbacks;
import com.google.android.gms.common.api.internal.OnConnectionFailedListener;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fa3 extends il2 {
    public final /* synthetic */ ne e;
    public final IBinder zze;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public fa3(ne neVar, int i, IBinder iBinder, Bundle bundle) {
        super(neVar, i, bundle);
        this.e = neVar;
        this.zze = iBinder;
    }

    @Override // defpackage.il2
    public final boolean a() {
        try {
            IBinder iBinder = this.zze;
            e03.g(iBinder);
            String interfaceDescriptor = iBinder.getInterfaceDescriptor();
            ne neVar = this.e;
            if (!neVar.e().equals(interfaceDescriptor)) {
                String strE = neVar.e();
                StringBuilder sb = new StringBuilder(strE.length() + 34 + String.valueOf(interfaceDescriptor).length());
                sb.append("service descriptor mismatch: ");
                sb.append(strE);
                sb.append(" vs. ");
                sb.append(interfaceDescriptor);
                Log.w("GmsClient", sb.toString());
                return false;
            }
            IInterface iInterfaceA = neVar.a(this.zze);
            if (iInterfaceA == null || !(neVar.j(2, 4, iInterfaceA) || neVar.j(3, 4, iInterfaceA))) {
                return false;
            }
            neVar.x = null;
            ke keVar = neVar.r;
            if (keVar == null) {
                return true;
            }
            ((ConnectionCallbacks) ((k11) keVar).b).onConnected(null);
            return true;
        } catch (RemoteException unused) {
            Log.w("GmsClient", "service probably died");
            return false;
        }
    }

    @Override // defpackage.il2
    public final void b(ConnectionResult connectionResult) {
        ne neVar = this.e;
        k11 k11Var = neVar.s;
        if (k11Var != null) {
            ((OnConnectionFailedListener) k11Var.b).onConnectionFailed(connectionResult);
        }
        neVar.h(connectionResult);
    }
}
