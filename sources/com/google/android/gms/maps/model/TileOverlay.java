package com.google.android.gms.maps.model;

import android.os.Parcel;
import android.os.RemoteException;
import defpackage.bq2;
import defpackage.jq2;
import defpackage.qf;
import defpackage.qz2;
import defpackage.ui2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class TileOverlay {
    public final jq2 a;

    public TileOverlay(jq2 jq2Var) {
        this.a = jq2Var;
    }

    public void clearTileCache() {
        try {
            bq2 bq2Var = (bq2) this.a;
            bq2Var.l1(bq2Var.i1(), 2);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof TileOverlay)) {
            return false;
        }
        try {
            jq2 jq2Var = this.a;
            jq2 jq2Var2 = ((TileOverlay) obj).a;
            bq2 bq2Var = (bq2) jq2Var;
            Parcel parcelI1 = bq2Var.i1();
            qz2.d(parcelI1, jq2Var2);
            Parcel parcelH1 = bq2Var.h1(parcelI1, 8);
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public boolean getFadeIn() {
        try {
            bq2 bq2Var = (bq2) this.a;
            Parcel parcelH1 = bq2Var.h1(bq2Var.i1(), 11);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public String getId() {
        try {
            bq2 bq2Var = (bq2) this.a;
            Parcel parcelH1 = bq2Var.h1(bq2Var.i1(), 3);
            String string = parcelH1.readString();
            parcelH1.recycle();
            return string;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public float getTransparency() {
        try {
            bq2 bq2Var = (bq2) this.a;
            Parcel parcelH1 = bq2Var.h1(bq2Var.i1(), 13);
            float f = parcelH1.readFloat();
            parcelH1.recycle();
            return f;
        } catch (RemoteException e) {
            ui2.g(e);
            return qf.HUE_RED;
        }
    }

    public float getZIndex() {
        try {
            bq2 bq2Var = (bq2) this.a;
            Parcel parcelH1 = bq2Var.h1(bq2Var.i1(), 5);
            float f = parcelH1.readFloat();
            parcelH1.recycle();
            return f;
        } catch (RemoteException e) {
            ui2.g(e);
            return qf.HUE_RED;
        }
    }

    public final int hashCode() {
        try {
            bq2 bq2Var = (bq2) this.a;
            Parcel parcelH1 = bq2Var.h1(bq2Var.i1(), 9);
            int i = parcelH1.readInt();
            parcelH1.recycle();
            return i;
        } catch (RemoteException e) {
            ui2.g(e);
            return 0;
        }
    }

    public boolean isVisible() {
        try {
            bq2 bq2Var = (bq2) this.a;
            Parcel parcelH1 = bq2Var.h1(bq2Var.i1(), 7);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public void remove() {
        try {
            bq2 bq2Var = (bq2) this.a;
            bq2Var.l1(bq2Var.i1(), 1);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setFadeIn(boolean z) {
        try {
            bq2 bq2Var = (bq2) this.a;
            Parcel parcelI1 = bq2Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            bq2Var.l1(parcelI1, 10);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setTransparency(float f) {
        try {
            bq2 bq2Var = (bq2) this.a;
            Parcel parcelI1 = bq2Var.i1();
            parcelI1.writeFloat(f);
            bq2Var.l1(parcelI1, 12);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setVisible(boolean z) {
        try {
            bq2 bq2Var = (bq2) this.a;
            Parcel parcelI1 = bq2Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            bq2Var.l1(parcelI1, 6);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setZIndex(float f) {
        try {
            bq2 bq2Var = (bq2) this.a;
            Parcel parcelI1 = bq2Var.i1();
            parcelI1.writeFloat(f);
            bq2Var.l1(parcelI1, 4);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }
}
