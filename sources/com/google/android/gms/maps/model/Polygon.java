package com.google.android.gms.maps.model;

import android.os.Parcel;
import android.os.RemoteException;
import com.google.android.gms.dynamic.IObjectWrapper;
import defpackage.ap2;
import defpackage.e03;
import defpackage.m81;
import defpackage.po2;
import defpackage.qf;
import defpackage.qz2;
import defpackage.ui2;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Polygon {
    public final ap2 a;

    public Polygon(ap2 ap2Var) {
        e03.g(ap2Var);
        this.a = ap2Var;
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof Polygon)) {
            return false;
        }
        try {
            ap2 ap2Var = this.a;
            ap2 ap2Var2 = ((Polygon) obj).a;
            po2 po2Var = (po2) ap2Var;
            Parcel parcelI1 = po2Var.i1();
            qz2.d(parcelI1, ap2Var2);
            Parcel parcelH1 = po2Var.h1(parcelI1, 19);
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public int getFillColor() {
        try {
            po2 po2Var = (po2) this.a;
            Parcel parcelH1 = po2Var.h1(po2Var.i1(), 12);
            int i = parcelH1.readInt();
            parcelH1.recycle();
            return i;
        } catch (RemoteException e) {
            ui2.g(e);
            return 0;
        }
    }

    public List<List<LatLng>> getHoles() {
        try {
            po2 po2Var = (po2) this.a;
            Parcel parcelH1 = po2Var.h1(po2Var.i1(), 6);
            ArrayList arrayList = parcelH1.readArrayList(qz2.a);
            parcelH1.recycle();
            return arrayList;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public String getId() {
        try {
            po2 po2Var = (po2) this.a;
            Parcel parcelH1 = po2Var.h1(po2Var.i1(), 2);
            String string = parcelH1.readString();
            parcelH1.recycle();
            return string;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public List<LatLng> getPoints() {
        try {
            po2 po2Var = (po2) this.a;
            Parcel parcelH1 = po2Var.h1(po2Var.i1(), 4);
            ArrayList arrayListCreateTypedArrayList = parcelH1.createTypedArrayList(LatLng.CREATOR);
            parcelH1.recycle();
            return arrayListCreateTypedArrayList;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public int getStrokeColor() {
        try {
            po2 po2Var = (po2) this.a;
            Parcel parcelH1 = po2Var.h1(po2Var.i1(), 10);
            int i = parcelH1.readInt();
            parcelH1.recycle();
            return i;
        } catch (RemoteException e) {
            ui2.g(e);
            return 0;
        }
    }

    public int getStrokeJointType() {
        try {
            po2 po2Var = (po2) this.a;
            Parcel parcelH1 = po2Var.h1(po2Var.i1(), 24);
            int i = parcelH1.readInt();
            parcelH1.recycle();
            return i;
        } catch (RemoteException e) {
            ui2.g(e);
            return 0;
        }
    }

    public List<PatternItem> getStrokePattern() {
        try {
            po2 po2Var = (po2) this.a;
            Parcel parcelH1 = po2Var.h1(po2Var.i1(), 26);
            ArrayList arrayListCreateTypedArrayList = parcelH1.createTypedArrayList(PatternItem.CREATOR);
            parcelH1.recycle();
            return PatternItem.a(arrayListCreateTypedArrayList);
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public float getStrokeWidth() {
        try {
            po2 po2Var = (po2) this.a;
            Parcel parcelH1 = po2Var.h1(po2Var.i1(), 8);
            float f = parcelH1.readFloat();
            parcelH1.recycle();
            return f;
        } catch (RemoteException e) {
            ui2.g(e);
            return qf.HUE_RED;
        }
    }

    public Object getTag() {
        try {
            po2 po2Var = (po2) this.a;
            Parcel parcelH1 = po2Var.h1(po2Var.i1(), 28);
            IObjectWrapper iObjectWrapperK1 = m81.k1(parcelH1.readStrongBinder());
            parcelH1.recycle();
            return m81.l1(iObjectWrapperK1);
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public float getZIndex() {
        try {
            po2 po2Var = (po2) this.a;
            Parcel parcelH1 = po2Var.h1(po2Var.i1(), 14);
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
            po2 po2Var = (po2) this.a;
            Parcel parcelH1 = po2Var.h1(po2Var.i1(), 20);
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
            po2 po2Var = (po2) this.a;
            Parcel parcelH1 = po2Var.h1(po2Var.i1(), 22);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public boolean isGeodesic() {
        try {
            po2 po2Var = (po2) this.a;
            Parcel parcelH1 = po2Var.h1(po2Var.i1(), 18);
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
            po2 po2Var = (po2) this.a;
            Parcel parcelH1 = po2Var.h1(po2Var.i1(), 16);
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
            po2 po2Var = (po2) this.a;
            po2Var.l1(po2Var.i1(), 1);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setClickable(boolean z) {
        try {
            po2 po2Var = (po2) this.a;
            Parcel parcelI1 = po2Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            po2Var.l1(parcelI1, 21);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setFillColor(int i) {
        try {
            po2 po2Var = (po2) this.a;
            Parcel parcelI1 = po2Var.i1();
            parcelI1.writeInt(i);
            po2Var.l1(parcelI1, 11);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setGeodesic(boolean z) {
        try {
            po2 po2Var = (po2) this.a;
            Parcel parcelI1 = po2Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            po2Var.l1(parcelI1, 17);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setHoles(List<? extends List<LatLng>> list) {
        try {
            po2 po2Var = (po2) this.a;
            Parcel parcelI1 = po2Var.i1();
            parcelI1.writeList(list);
            po2Var.l1(parcelI1, 5);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setPoints(List<LatLng> list) {
        try {
            e03.h(list, "points must not be null.");
            po2 po2Var = (po2) this.a;
            Parcel parcelI1 = po2Var.i1();
            parcelI1.writeTypedList(list);
            po2Var.l1(parcelI1, 3);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setStrokeColor(int i) {
        try {
            po2 po2Var = (po2) this.a;
            Parcel parcelI1 = po2Var.i1();
            parcelI1.writeInt(i);
            po2Var.l1(parcelI1, 9);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setStrokeJointType(int i) {
        try {
            po2 po2Var = (po2) this.a;
            Parcel parcelI1 = po2Var.i1();
            parcelI1.writeInt(i);
            po2Var.l1(parcelI1, 23);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setStrokePattern(List<PatternItem> list) {
        try {
            po2 po2Var = (po2) this.a;
            Parcel parcelI1 = po2Var.i1();
            parcelI1.writeTypedList(list);
            po2Var.l1(parcelI1, 25);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setStrokeWidth(float f) {
        try {
            po2 po2Var = (po2) this.a;
            Parcel parcelI1 = po2Var.i1();
            parcelI1.writeFloat(f);
            po2Var.l1(parcelI1, 7);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setTag(Object obj) {
        try {
            ap2 ap2Var = this.a;
            m81 m81Var = new m81(obj);
            po2 po2Var = (po2) ap2Var;
            Parcel parcelI1 = po2Var.i1();
            qz2.d(parcelI1, m81Var);
            po2Var.l1(parcelI1, 27);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setVisible(boolean z) {
        try {
            po2 po2Var = (po2) this.a;
            Parcel parcelI1 = po2Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            po2Var.l1(parcelI1, 15);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setZIndex(float f) {
        try {
            po2 po2Var = (po2) this.a;
            Parcel parcelI1 = po2Var.i1();
            parcelI1.writeFloat(f);
            po2Var.l1(parcelI1, 13);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }
}
