package defpackage;

import android.os.Bundle;
import android.os.Parcel;
import android.os.RemoteException;
import com.google.ads.mediation.AbstractAdViewAdapter;
import com.google.ads.mediation.admob.AdMobAdapter;
import com.google.android.gms.ads.VideoController;
import com.google.android.gms.dynamic.IObjectWrapper;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ku2 extends au2 {
    public final o73 a;

    public ku2(o73 o73Var) {
        this.a = o73Var;
    }

    @Override // defpackage.au2
    public final void h1(bu2 bu2Var) {
        String string;
        String string2;
        String string3;
        String string4;
        Double dValueOf;
        String string5;
        String string6;
        cu2 cu2Var = new cu2(bu2Var);
        o73 o73Var = this.a;
        o73Var.getClass();
        sl2 sl2Var = new sl2();
        sl2Var.l = new Bundle();
        bu2 bu2Var2 = (bu2) cu2Var.b;
        Object objL1 = null;
        try {
            Parcel parcelM1 = bu2Var2.m1(bu2Var2.i1(), 2);
            string = parcelM1.readString();
            parcelM1.recycle();
        } catch (RemoteException e) {
            li3.d("", e);
            string = null;
        }
        sl2Var.a = string;
        sl2Var.b = (ArrayList) cu2Var.c;
        try {
            Parcel parcelM2 = bu2Var2.m1(bu2Var2.i1(), 4);
            string2 = parcelM2.readString();
            parcelM2.recycle();
        } catch (RemoteException e2) {
            li3.d("", e2);
            string2 = null;
        }
        sl2Var.c = string2;
        sl2Var.d = (lt2) cu2Var.e;
        try {
            Parcel parcelM3 = bu2Var2.m1(bu2Var2.i1(), 6);
            string3 = parcelM3.readString();
            parcelM3.recycle();
        } catch (RemoteException e3) {
            li3.d("", e3);
            string3 = null;
        }
        sl2Var.e = string3;
        try {
            Parcel parcelM4 = bu2Var2.m1(bu2Var2.i1(), 7);
            string4 = parcelM4.readString();
            parcelM4.recycle();
        } catch (RemoteException e4) {
            li3.d("", e4);
            string4 = null;
        }
        sl2Var.f = string4;
        try {
            Parcel parcelM5 = bu2Var2.m1(bu2Var2.i1(), 8);
            double d = parcelM5.readDouble();
            parcelM5.recycle();
            dValueOf = d == -1.0d ? null : Double.valueOf(d);
        } catch (RemoteException e5) {
            li3.d("", e5);
        }
        sl2Var.g = dValueOf;
        try {
            Parcel parcelM6 = bu2Var2.m1(bu2Var2.i1(), 9);
            string5 = parcelM6.readString();
            parcelM6.recycle();
        } catch (RemoteException e6) {
            li3.d("", e6);
            string5 = null;
        }
        sl2Var.h = string5;
        try {
            Parcel parcelM7 = bu2Var2.m1(bu2Var2.i1(), 10);
            string6 = parcelM7.readString();
            parcelM7.recycle();
        } catch (RemoteException e7) {
            li3.d("", e7);
            string6 = null;
        }
        sl2Var.i = string6;
        try {
            Parcel parcelM8 = bu2Var2.m1(bu2Var2.i1(), 19);
            IObjectWrapper iObjectWrapperK1 = m81.k1(parcelM8.readStrongBinder());
            parcelM8.recycle();
            if (iObjectWrapperK1 != null) {
                objL1 = m81.l1(iObjectWrapperK1);
            }
        } catch (RemoteException e8) {
            li3.d("", e8);
        }
        sl2Var.k = objL1;
        sl2Var.m = true;
        sl2Var.n = true;
        VideoController videoController = (VideoController) cu2Var.f;
        try {
            if (bu2Var2.s1() != null) {
                videoController.a(bu2Var2.s1());
            }
        } catch (RemoteException e9) {
            li3.d("Exception occurred while getting video controller", e9);
        }
        sl2Var.j = videoController;
        kz0 kz0Var = o73Var.b;
        AbstractAdViewAdapter abstractAdViewAdapter = o73Var.a;
        ao aoVar = (ao) kz0Var;
        aoVar.getClass();
        e03.e("#008 Must be called on the main UI thread.");
        li3.b("Adapter called onAdLoaded.");
        aoVar.c = sl2Var;
        if (!(abstractAdViewAdapter instanceof AdMobAdapter)) {
            new VideoController().a(new uv2());
        }
        try {
            ((tv2) aoVar.b).w();
        } catch (RemoteException e10) {
            li3.g("#007 Could not call remote method.", e10);
        }
    }
}
