package defpackage;

import android.app.PendingIntent;
import android.os.Bundle;
import android.os.Looper;
import android.os.Message;
import android.text.TextUtils;
import android.util.Log;
import com.google.android.gms.common.ConnectionResult;
import com.google.android.gms.common.api.internal.ConnectionCallbacks;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class lr2 extends yk2 {
    public final /* synthetic */ ne a;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public lr2(ne neVar, Looper looper) {
        super(looper, (byte) 3);
        this.a = neVar;
    }

    @Override // android.os.Handler
    public final void handleMessage(Message message) {
        Boolean bool;
        il2 il2Var;
        ne neVar = this.a;
        int i = neVar.zzd.get();
        int i2 = message.arg1;
        int i3 = message.what;
        if (i != i2) {
            if ((i3 == 2 || i3 == 1 || i3 == 7) && (il2Var = (il2) message.obj) != null) {
                il2Var.c();
                return;
            }
            return;
        }
        if ((i3 == 1 || i3 == 7 || i3 == 4 || i3 == 5) && !neVar.isConnecting()) {
            il2 il2Var2 = (il2) message.obj;
            if (il2Var2 != null) {
                il2Var2.c();
                return;
            }
            return;
        }
        int i4 = message.what;
        if (i4 == 4) {
            neVar.x = new ConnectionResult(message.arg2);
            if (!neVar.y && !TextUtils.isEmpty(neVar.e()) && !TextUtils.isEmpty(null)) {
                try {
                    Class.forName(neVar.e());
                    if (!neVar.y) {
                        neVar.l(3, null);
                        return;
                    }
                } catch (ClassNotFoundException unused) {
                }
            }
            ConnectionResult connectionResult = neVar.x;
            if (connectionResult == null) {
                connectionResult = new ConnectionResult(8);
            }
            neVar.zzc.c(connectionResult);
            neVar.h(connectionResult);
            return;
        }
        if (i4 == 5) {
            ConnectionResult connectionResult2 = neVar.x;
            if (connectionResult2 == null) {
                connectionResult2 = new ConnectionResult(8);
            }
            neVar.zzc.c(connectionResult2);
            neVar.h(connectionResult2);
            return;
        }
        if (i4 == 3) {
            Object obj = message.obj;
            ConnectionResult connectionResult3 = new ConnectionResult(message.arg2, obj instanceof PendingIntent ? (PendingIntent) obj : null);
            neVar.zzc.c(connectionResult3);
            neVar.h(connectionResult3);
            return;
        }
        if (i4 == 6) {
            neVar.l(5, null);
            ke keVar = neVar.r;
            if (keVar != null) {
                ((ConnectionCallbacks) ((k11) keVar).b).onConnectionSuspended(message.arg2);
            }
            neVar.i(message.arg2);
            neVar.j(5, 1, null);
            return;
        }
        if (i4 == 2 && !neVar.isConnected()) {
            il2 il2Var3 = (il2) message.obj;
            if (il2Var3 != null) {
                il2Var3.c();
                return;
            }
            return;
        }
        int i5 = message.what;
        if (i5 != 2 && i5 != 1 && i5 != 7) {
            StringBuilder sb = new StringBuilder(String.valueOf(i5).length() + 34);
            sb.append("Don't know how to handle message: ");
            sb.append(i5);
            Log.wtf("GmsClient", sb.toString(), new Exception());
            return;
        }
        il2 il2Var4 = (il2) message.obj;
        synchronized (il2Var4) {
            try {
                bool = il2Var4.a;
                if (il2Var4.b) {
                    String string = il2Var4.toString();
                    StringBuilder sb2 = new StringBuilder(string.length() + 47);
                    sb2.append("Callback proxy ");
                    sb2.append(string);
                    sb2.append(" being reused. This is not safe.");
                    Log.w("GmsClient", sb2.toString());
                }
            } catch (Throwable th) {
                throw th;
            }
        }
        if (bool != null) {
            ne neVar2 = il2Var4.d;
            int i6 = il2Var4.zza;
            if (i6 != 0) {
                neVar2.l(1, null);
                Bundle bundle = il2Var4.zzb;
                il2Var4.b(new ConnectionResult(i6, bundle != null ? (PendingIntent) bundle.getParcelable(ne.KEY_PENDING_INTENT) : null));
            } else if (!il2Var4.a()) {
                neVar2.l(1, null);
                il2Var4.b(new ConnectionResult(8, null));
            }
        }
        synchronized (il2Var4) {
            il2Var4.b = true;
        }
        il2Var4.c();
    }
}
