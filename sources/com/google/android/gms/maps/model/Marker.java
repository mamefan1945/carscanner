package com.google.android.gms.maps.model;

import android.os.Parcel;
import android.os.RemoteException;
import com.google.android.gms.dynamic.IObjectWrapper;
import defpackage.e03;
import defpackage.jj1;
import defpackage.kn2;
import defpackage.m81;
import defpackage.qf;
import defpackage.qz2;
import defpackage.ui2;
import defpackage.wn2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class Marker {
    protected final wn2 zza;

    public Marker(wn2 wn2Var) {
        e03.g(wn2Var);
        this.zza = wn2Var;
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof Marker)) {
            return false;
        }
        try {
            wn2 wn2Var = this.zza;
            wn2 wn2Var2 = ((Marker) obj).zza;
            kn2 kn2Var = (kn2) wn2Var;
            Parcel parcelI1 = kn2Var.i1();
            qz2.d(parcelI1, wn2Var2);
            Parcel parcelH1 = kn2Var.h1(parcelI1, 16);
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public float getAlpha() {
        try {
            kn2 kn2Var = (kn2) this.zza;
            Parcel parcelH1 = kn2Var.h1(kn2Var.i1(), 26);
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
            kn2 kn2Var = (kn2) this.zza;
            Parcel parcelH1 = kn2Var.h1(kn2Var.i1(), 2);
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
            kn2 kn2Var = (kn2) this.zza;
            Parcel parcelH1 = kn2Var.h1(kn2Var.i1(), 4);
            LatLng latLng = (LatLng) qz2.a(parcelH1, LatLng.CREATOR);
            parcelH1.recycle();
            return latLng;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public float getRotation() {
        try {
            kn2 kn2Var = (kn2) this.zza;
            Parcel parcelH1 = kn2Var.h1(kn2Var.i1(), 23);
            float f = parcelH1.readFloat();
            parcelH1.recycle();
            return f;
        } catch (RemoteException e) {
            ui2.g(e);
            return qf.HUE_RED;
        }
    }

    public String getSnippet() {
        try {
            kn2 kn2Var = (kn2) this.zza;
            Parcel parcelH1 = kn2Var.h1(kn2Var.i1(), 8);
            String string = parcelH1.readString();
            parcelH1.recycle();
            return string;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public Object getTag() {
        try {
            kn2 kn2Var = (kn2) this.zza;
            Parcel parcelH1 = kn2Var.h1(kn2Var.i1(), 30);
            IObjectWrapper iObjectWrapperK1 = m81.k1(parcelH1.readStrongBinder());
            parcelH1.recycle();
            return m81.l1(iObjectWrapperK1);
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public String getTitle() {
        try {
            kn2 kn2Var = (kn2) this.zza;
            Parcel parcelH1 = kn2Var.h1(kn2Var.i1(), 6);
            String string = parcelH1.readString();
            parcelH1.recycle();
            return string;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public float getZIndex() {
        try {
            kn2 kn2Var = (kn2) this.zza;
            Parcel parcelH1 = kn2Var.h1(kn2Var.i1(), 28);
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
            kn2 kn2Var = (kn2) this.zza;
            Parcel parcelH1 = kn2Var.h1(kn2Var.i1(), 17);
            int i = parcelH1.readInt();
            parcelH1.recycle();
            return i;
        } catch (RemoteException e) {
            ui2.g(e);
            return 0;
        }
    }

    public void hideInfoWindow() {
        try {
            kn2 kn2Var = (kn2) this.zza;
            kn2Var.l1(kn2Var.i1(), 12);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public boolean isDraggable() {
        try {
            kn2 kn2Var = (kn2) this.zza;
            Parcel parcelH1 = kn2Var.h1(kn2Var.i1(), 10);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public boolean isFlat() {
        try {
            kn2 kn2Var = (kn2) this.zza;
            Parcel parcelH1 = kn2Var.h1(kn2Var.i1(), 21);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public boolean isInfoWindowShown() {
        try {
            kn2 kn2Var = (kn2) this.zza;
            Parcel parcelH1 = kn2Var.h1(kn2Var.i1(), 13);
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
            kn2 kn2Var = (kn2) this.zza;
            Parcel parcelH1 = kn2Var.h1(kn2Var.i1(), 15);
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
            kn2 kn2Var = (kn2) this.zza;
            kn2Var.l1(kn2Var.i1(), 1);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setAlpha(float f) {
        try {
            kn2 kn2Var = (kn2) this.zza;
            Parcel parcelI1 = kn2Var.i1();
            parcelI1.writeFloat(f);
            kn2Var.l1(parcelI1, 25);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setAnchor(float f, float f2) {
        try {
            kn2 kn2Var = (kn2) this.zza;
            Parcel parcelI1 = kn2Var.i1();
            parcelI1.writeFloat(f);
            parcelI1.writeFloat(f2);
            kn2Var.l1(parcelI1, 19);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setDraggable(boolean z) {
        try {
            kn2 kn2Var = (kn2) this.zza;
            Parcel parcelI1 = kn2Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            kn2Var.l1(parcelI1, 9);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setFlat(boolean z) {
        try {
            kn2 kn2Var = (kn2) this.zza;
            Parcel parcelI1 = kn2Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            kn2Var.l1(parcelI1, 20);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setIcon(BitmapDescriptor bitmapDescriptor) {
        try {
            if (bitmapDescriptor == null) {
                kn2 kn2Var = (kn2) this.zza;
                Parcel parcelI1 = kn2Var.i1();
                qz2.d(parcelI1, null);
                kn2Var.l1(parcelI1, 18);
                return;
            }
            IObjectWrapper iObjectWrapperZza = bitmapDescriptor.zza();
            kn2 kn2Var2 = (kn2) this.zza;
            Parcel parcelI2 = kn2Var2.i1();
            qz2.d(parcelI2, iObjectWrapperZza);
            kn2Var2.l1(parcelI2, 18);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setInfoWindowAnchor(float f, float f2) {
        try {
            kn2 kn2Var = (kn2) this.zza;
            Parcel parcelI1 = kn2Var.i1();
            parcelI1.writeFloat(f);
            parcelI1.writeFloat(f2);
            kn2Var.l1(parcelI1, 24);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setPosition(LatLng latLng) {
        if (latLng == null) {
            jj1.h("latlng cannot be null - a position is required.");
            return;
        }
        try {
            kn2 kn2Var = (kn2) this.zza;
            Parcel parcelI1 = kn2Var.i1();
            qz2.c(parcelI1, latLng);
            kn2Var.l1(parcelI1, 3);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setRotation(float f) {
        try {
            kn2 kn2Var = (kn2) this.zza;
            Parcel parcelI1 = kn2Var.i1();
            parcelI1.writeFloat(f);
            kn2Var.l1(parcelI1, 22);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setSnippet(String str) {
        try {
            kn2 kn2Var = (kn2) this.zza;
            Parcel parcelI1 = kn2Var.i1();
            parcelI1.writeString(str);
            kn2Var.l1(parcelI1, 7);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setTag(Object obj) {
        try {
            wn2 wn2Var = this.zza;
            m81 m81Var = new m81(obj);
            kn2 kn2Var = (kn2) wn2Var;
            Parcel parcelI1 = kn2Var.i1();
            qz2.d(parcelI1, m81Var);
            kn2Var.l1(parcelI1, 29);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setTitle(String str) {
        try {
            kn2 kn2Var = (kn2) this.zza;
            Parcel parcelI1 = kn2Var.i1();
            parcelI1.writeString(str);
            kn2Var.l1(parcelI1, 5);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setVisible(boolean z) {
        try {
            kn2 kn2Var = (kn2) this.zza;
            Parcel parcelI1 = kn2Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            kn2Var.l1(parcelI1, 14);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setZIndex(float f) {
        try {
            kn2 kn2Var = (kn2) this.zza;
            Parcel parcelI1 = kn2Var.i1();
            parcelI1.writeFloat(f);
            kn2Var.l1(parcelI1, 27);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void showInfoWindow() {
        try {
            kn2 kn2Var = (kn2) this.zza;
            kn2Var.l1(kn2Var.i1(), 11);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }
}
