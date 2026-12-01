package com.google.android.gms.maps.model;

import android.os.Parcel;
import android.os.RemoteException;
import defpackage.aj3;
import defpackage.bw;
import defpackage.e03;
import defpackage.ek3;
import defpackage.ui2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class Feature {
    public final ek3 a;

    public Feature(ek3 ek3Var) {
        this.a = ek3Var;
    }

    public static Feature a(ek3 ek3Var) {
        e03.g(ek3Var);
        try {
            aj3 aj3Var = (aj3) ek3Var;
            Parcel parcelH1 = aj3Var.h1(aj3Var.i1(), 1);
            int i = parcelH1.readInt();
            parcelH1.recycle();
            if (i == 1) {
                return new bw(ek3Var);
            }
            if (i == 2) {
                return new bw(ek3Var);
            }
            return null;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public String getFeatureType() {
        try {
            aj3 aj3Var = (aj3) this.a;
            Parcel parcelH1 = aj3Var.h1(aj3Var.i1(), 2);
            String string = parcelH1.readString();
            parcelH1.recycle();
            return string;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }
}
