package defpackage;

import android.os.Bundle;
import android.os.IBinder;
import android.os.Parcel;
import android.util.Log;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class f43 extends jj2 {
    public ne b;
    public final int c;

    public f43(ne neVar, int i) {
        super("com.google.android.gms.common.internal.IGmsCallbacks", (byte) 2);
        this.b = neVar;
        this.c = i;
    }

    @Override // defpackage.jj2
    public final boolean h1(int i, Parcel parcel, Parcel parcel2) {
        if (i == 1) {
            int i2 = parcel.readInt();
            IBinder strongBinder = parcel.readStrongBinder();
            Bundle bundle = (Bundle) yz2.a(parcel, Bundle.CREATOR);
            yz2.c(parcel);
            e03.h(this.b, "onPostInitComplete can be called only once per call to getRemoteService");
            ne neVar = this.b;
            int i3 = this.c;
            neVar.getClass();
            fa3 fa3Var = new fa3(neVar, i2, strongBinder, bundle);
            lr2 lr2Var = neVar.j;
            lr2Var.sendMessage(lr2Var.obtainMessage(1, i3, -1, fa3Var));
            this.b = null;
        } else if (i == 2) {
            parcel.readInt();
            yz2.c(parcel);
            Log.wtf("GmsClient", "received deprecated onAccountValidationComplete callback, ignoring", new Exception());
        } else {
            if (i != 3) {
                return false;
            }
            int i4 = parcel.readInt();
            IBinder strongBinder2 = parcel.readStrongBinder();
            df3 df3Var = (df3) yz2.a(parcel, df3.CREATOR);
            yz2.c(parcel);
            ne neVar2 = this.b;
            e03.h(neVar2, "onPostInitCompleteWithConnectionInfo can be called only once per call togetRemoteService");
            e03.g(df3Var);
            neVar2.z = df3Var;
            if (neVar2 instanceof e73) {
                ar arVar = df3Var.d;
                rm1 rm1VarA = rm1.a();
                sm1 sm1Var = arVar == null ? null : arVar.a;
                synchronized (rm1VarA) {
                    try {
                        if (sm1Var == null) {
                            sm1Var = rm1.c;
                        } else {
                            sm1 sm1Var2 = rm1VarA.a;
                            if (sm1Var2 == null || sm1Var2.a < sm1Var.a) {
                            }
                        }
                        rm1VarA.a = sm1Var;
                    } catch (Throwable th) {
                        throw th;
                    }
                }
            }
            Bundle bundle2 = df3Var.a;
            e03.h(this.b, "onPostInitComplete can be called only once per call to getRemoteService");
            ne neVar3 = this.b;
            int i5 = this.c;
            neVar3.getClass();
            fa3 fa3Var2 = new fa3(neVar3, i4, strongBinder2, bundle2);
            lr2 lr2Var2 = neVar3.j;
            lr2Var2.sendMessage(lr2Var2.obtainMessage(1, i5, -1, fa3Var2));
            this.b = null;
        }
        parcel2.writeNoException();
        return true;
    }
}
