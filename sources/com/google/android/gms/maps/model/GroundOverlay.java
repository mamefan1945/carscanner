package com.google.android.gms.maps.model;

import android.os.Parcel;
import android.os.RemoteException;
import com.google.android.gms.dynamic.IObjectWrapper;
import defpackage.e03;
import defpackage.jm3;
import defpackage.m81;
import defpackage.qf;
import defpackage.qz2;
import defpackage.tm3;
import defpackage.ui2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class GroundOverlay {
    public final tm3 a;

    public GroundOverlay(tm3 tm3Var) {
        e03.g(tm3Var);
        this.a = tm3Var;
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof GroundOverlay)) {
            return false;
        }
        try {
            tm3 tm3Var = this.a;
            tm3 tm3Var2 = ((GroundOverlay) obj).a;
            jm3 jm3Var = (jm3) tm3Var;
            Parcel parcelI1 = jm3Var.i1();
            qz2.d(parcelI1, tm3Var2);
            Parcel parcelH1 = jm3Var.h1(parcelI1, 19);
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public float getBearing() {
        try {
            jm3 jm3Var = (jm3) this.a;
            Parcel parcelH1 = jm3Var.h1(jm3Var.i1(), 12);
            float f = parcelH1.readFloat();
            parcelH1.recycle();
            return f;
        } catch (RemoteException e) {
            ui2.g(e);
            return qf.HUE_RED;
        }
    }

    public LatLngBounds getBounds() {
        try {
            jm3 jm3Var = (jm3) this.a;
            Parcel parcelH1 = jm3Var.h1(jm3Var.i1(), 10);
            LatLngBounds latLngBounds = (LatLngBounds) qz2.a(parcelH1, LatLngBounds.CREATOR);
            parcelH1.recycle();
            return latLngBounds;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public float getHeight() {
        try {
            jm3 jm3Var = (jm3) this.a;
            Parcel parcelH1 = jm3Var.h1(jm3Var.i1(), 8);
            float f = parcelH1.readFloat();
            parcelH1.recycle();
            return f;
        } catch (RemoteException e) {
            ui2.g(e);
            return qf.HUE_RED;
        }
    }

    public String getId() {
        try {
            jm3 jm3Var = (jm3) this.a;
            Parcel parcelH1 = jm3Var.h1(jm3Var.i1(), 2);
            String string = parcelH1.readString();
            parcelH1.recycle();
            return string;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public LatLng getPosition() {
        try {
            jm3 jm3Var = (jm3) this.a;
            Parcel parcelH1 = jm3Var.h1(jm3Var.i1(), 4);
            LatLng latLng = (LatLng) qz2.a(parcelH1, LatLng.CREATOR);
            parcelH1.recycle();
            return latLng;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public Object getTag() {
        try {
            jm3 jm3Var = (jm3) this.a;
            Parcel parcelH1 = jm3Var.h1(jm3Var.i1(), 25);
            IObjectWrapper iObjectWrapperK1 = m81.k1(parcelH1.readStrongBinder());
            parcelH1.recycle();
            return m81.l1(iObjectWrapperK1);
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public float getTransparency() {
        try {
            jm3 jm3Var = (jm3) this.a;
            Parcel parcelH1 = jm3Var.h1(jm3Var.i1(), 18);
            float f = parcelH1.readFloat();
            parcelH1.recycle();
            return f;
        } catch (RemoteException e) {
            ui2.g(e);
            return qf.HUE_RED;
        }
    }

    public float getWidth() {
        try {
            jm3 jm3Var = (jm3) this.a;
            Parcel parcelH1 = jm3Var.h1(jm3Var.i1(), 7);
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
            jm3 jm3Var = (jm3) this.a;
            Parcel parcelH1 = jm3Var.h1(jm3Var.i1(), 14);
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
            jm3 jm3Var = (jm3) this.a;
            Parcel parcelH1 = jm3Var.h1(jm3Var.i1(), 20);
            int i = parcelH1.readInt();
            parcelH1.recycle();
            return i;
        } catch (RemoteException e) {
            ui2.g(e);
            return 0;
        }
    }

    public boolean isClickable() {
        try {
            jm3 jm3Var = (jm3) this.a;
            Parcel parcelH1 = jm3Var.h1(jm3Var.i1(), 23);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public boolean isVisible() {
        try {
            jm3 jm3Var = (jm3) this.a;
            Parcel parcelH1 = jm3Var.h1(jm3Var.i1(), 16);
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
            jm3 jm3Var = (jm3) this.a;
            jm3Var.l1(jm3Var.i1(), 1);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setBearing(float f) {
        try {
            jm3 jm3Var = (jm3) this.a;
            Parcel parcelI1 = jm3Var.i1();
            parcelI1.writeFloat(f);
            jm3Var.l1(parcelI1, 11);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setClickable(boolean z) {
        try {
            jm3 jm3Var = (jm3) this.a;
            Parcel parcelI1 = jm3Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            jm3Var.l1(parcelI1, 22);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setDimensions(float f, float f2) {
        try {
            jm3 jm3Var = (jm3) this.a;
            Parcel parcelI1 = jm3Var.i1();
            parcelI1.writeFloat(f);
            parcelI1.writeFloat(f2);
            jm3Var.l1(parcelI1, 6);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setImage(BitmapDescriptor bitmapDescriptor) {
        e03.h(bitmapDescriptor, "imageDescriptor must not be null");
        try {
            IObjectWrapper iObjectWrapperZza = bitmapDescriptor.zza();
            jm3 jm3Var = (jm3) this.a;
            Parcel parcelI1 = jm3Var.i1();
            qz2.d(parcelI1, iObjectWrapperZza);
            jm3Var.l1(parcelI1, 21);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setPosition(LatLng latLng) {
        try {
            jm3 jm3Var = (jm3) this.a;
            Parcel parcelI1 = jm3Var.i1();
            qz2.c(parcelI1, latLng);
            jm3Var.l1(parcelI1, 3);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setPositionFromBounds(LatLngBounds latLngBounds) {
        try {
            jm3 jm3Var = (jm3) this.a;
            Parcel parcelI1 = jm3Var.i1();
            qz2.c(parcelI1, latLngBounds);
            jm3Var.l1(parcelI1, 9);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setTag(Object obj) {
        try {
            tm3 tm3Var = this.a;
            m81 m81Var = new m81(obj);
            jm3 jm3Var = (jm3) tm3Var;
            Parcel parcelI1 = jm3Var.i1();
            qz2.d(parcelI1, m81Var);
            jm3Var.l1(parcelI1, 24);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setTransparency(float f) {
        try {
            jm3 jm3Var = (jm3) this.a;
            Parcel parcelI1 = jm3Var.i1();
            parcelI1.writeFloat(f);
            jm3Var.l1(parcelI1, 17);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setVisible(boolean z) {
        try {
            jm3 jm3Var = (jm3) this.a;
            Parcel parcelI1 = jm3Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            jm3Var.l1(parcelI1, 15);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setZIndex(float f) {
        try {
            jm3 jm3Var = (jm3) this.a;
            Parcel parcelI1 = jm3Var.i1();
            parcelI1.writeFloat(f);
            jm3Var.l1(parcelI1, 13);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setDimensions(float f) {
        try {
            jm3 jm3Var = (jm3) this.a;
            Parcel parcelI1 = jm3Var.i1();
            parcelI1.writeFloat(f);
            jm3Var.l1(parcelI1, 5);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }
}
