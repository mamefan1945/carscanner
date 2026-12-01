package defpackage;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;
import com.google.android.gms.ads.VideoController;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class cu2 implements x23 {
    public final /* synthetic */ byte a;
    public final Object b;
    public final Object c;
    public final Object d;
    public final Object e;
    public final Object f;

    public cu2(bu2 bu2Var) {
        a53 v43Var;
        kt2 jt2Var;
        int i = 0;
        this.a = (byte) 0;
        this.c = new ArrayList();
        this.f = new VideoController();
        this.d = new ArrayList();
        this.b = bu2Var;
        lt2 lt2Var = null;
        try {
            Parcel parcelM1 = bu2Var.m1(bu2Var.i1(), 3);
            ArrayList arrayList = parcelM1.readArrayList(sq2.a);
            parcelM1.recycle();
            if (arrayList != null) {
                int size = arrayList.size();
                int i2 = 0;
                while (i2 < size) {
                    Object obj = arrayList.get(i2);
                    i2++;
                    if (obj instanceof IBinder) {
                        IBinder iBinder = (IBinder) obj;
                        IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.gms.ads.internal.formats.client.INativeAdImage");
                        jt2Var = iInterfaceQueryLocalInterface instanceof kt2 ? (kt2) iInterfaceQueryLocalInterface : new jt2(iBinder);
                    } else {
                        jt2Var = null;
                    }
                    if (jt2Var != null) {
                        ((ArrayList) this.c).add(new lt2(jt2Var));
                    }
                }
            }
        } catch (RemoteException e) {
            li3.d("", e);
        }
        try {
            bu2 bu2Var2 = (bu2) this.b;
            Parcel parcelM2 = bu2Var2.m1(bu2Var2.i1(), 23);
            ArrayList arrayList2 = parcelM2.readArrayList(sq2.a);
            parcelM2.recycle();
            if (arrayList2 != null) {
                int size2 = arrayList2.size();
                while (i < size2) {
                    Object obj2 = arrayList2.get(i);
                    i++;
                    if (obj2 instanceof IBinder) {
                        IBinder iBinder2 = (IBinder) obj2;
                        int i3 = x43.a;
                        IInterface iInterfaceQueryLocalInterface2 = iBinder2.queryLocalInterface("com.google.android.gms.ads.internal.client.IMuteThisAdReason");
                        v43Var = iInterfaceQueryLocalInterface2 instanceof a53 ? (a53) iInterfaceQueryLocalInterface2 : new v43(iBinder2, "com.google.android.gms.ads.internal.client.IMuteThisAdReason", (byte) 5);
                    } else {
                        v43Var = null;
                    }
                    if (v43Var != null) {
                        ((ArrayList) this.d).add(new f53(v43Var));
                    }
                }
            }
        } catch (RemoteException e2) {
            li3.d("", e2);
        }
        try {
            kt2 kt2VarU1 = ((bu2) this.b).u1();
            if (kt2VarU1 != null) {
                lt2Var = new lt2(kt2VarU1);
            }
        } catch (RemoteException e3) {
            li3.d("", e3);
        }
        this.e = lt2Var;
        try {
            if (((bu2) this.b).t1() != null) {
                new k11(((bu2) this.b).t1());
            }
        } catch (RemoteException e4) {
            li3.d("", e4);
        }
    }

    @Override // defpackage.x23
    /* JADX INFO: renamed from: a */
    public /* bridge */ /* synthetic */ Object mo70a() {
        byte b = this.a;
        Object obj = this.f;
        Object obj2 = this.e;
        Object obj3 = this.d;
        Object obj4 = this.c;
        Object obj5 = this.b;
        switch (b) {
            case 1:
                Object objMo70a = ((x23) obj5).mo70a();
                return new s03((iu2) objMo70a, q23.b((l03) obj4), q23.b((l03) obj3), (j23) ((x23) obj2).mo70a(), (u73) ((x23) obj).mo70a());
            default:
                Object objMo70a2 = ((x23) obj5).mo70a();
                return new t83((iu2) objMo70a2, q23.b((l03) obj4), (u43) ((x23) obj3).mo70a(), q23.b((x23) obj2), (j23) ((x23) obj).mo70a());
        }
    }

    public /* synthetic */ cu2(x23 x23Var, l03 l03Var, x23 x23Var2, x23 x23Var3, x23 x23Var4, byte b) {
        this.a = b;
        this.b = x23Var;
        this.c = l03Var;
        this.d = x23Var2;
        this.e = x23Var3;
        this.f = x23Var4;
    }
}
