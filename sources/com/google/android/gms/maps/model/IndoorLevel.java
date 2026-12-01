package com.google.android.gms.maps.model;

import android.os.Parcel;
import android.os.RemoteException;
import defpackage.am2;
import defpackage.e03;
import defpackage.lm2;
import defpackage.qz2;
import defpackage.ui2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class IndoorLevel {
    public final lm2 a;

    public IndoorLevel(lm2 lm2Var) {
        e03.g(lm2Var);
        this.a = lm2Var;
    }

    public void activate() {
        try {
            am2 am2Var = (am2) this.a;
            am2Var.l1(am2Var.i1(), 3);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof IndoorLevel)) {
            return false;
        }
        try {
            lm2 lm2Var = this.a;
            lm2 lm2Var2 = ((IndoorLevel) obj).a;
            am2 am2Var = (am2) lm2Var;
            Parcel parcelI1 = am2Var.i1();
            qz2.d(parcelI1, lm2Var2);
            Parcel parcelH1 = am2Var.h1(parcelI1, 4);
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public String getName() {
        try {
            am2 am2Var = (am2) this.a;
            Parcel parcelH1 = am2Var.h1(am2Var.i1(), 1);
            String string = parcelH1.readString();
            parcelH1.recycle();
            return string;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public String getShortName() {
        try {
            am2 am2Var = (am2) this.a;
            Parcel parcelH1 = am2Var.h1(am2Var.i1(), 2);
            String string = parcelH1.readString();
            parcelH1.recycle();
            return string;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public final int hashCode() {
        try {
            am2 am2Var = (am2) this.a;
            Parcel parcelH1 = am2Var.h1(am2Var.i1(), 5);
            int i = parcelH1.readInt();
            parcelH1.recycle();
            return i;
        } catch (RemoteException e) {
            ui2.g(e);
            return 0;
        }
    }
}
