package com.google.android.gms.ads;

import android.os.Bundle;
import android.os.Parcel;
import android.os.RemoteException;
import defpackage.hm3;
import defpackage.is2;
import defpackage.li3;
import defpackage.p63;
import defpackage.sq2;
import defpackage.y63;
import java.util.ArrayList;
import java.util.List;
import org.json.JSONArray;
import org.json.JSONException;
import org.json.JSONObject;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ResponseInfo {
    public final y63 a;
    public final ArrayList b = new ArrayList();
    public final AdapterResponseInfo c;

    public ResponseInfo(y63 y63Var) {
        this.a = y63Var;
        if (y63Var != null) {
            try {
                p63 p63Var = (p63) y63Var;
                Parcel parcelM1 = p63Var.m1(p63Var.i1(), 3);
                ArrayList arrayListCreateTypedArrayList = parcelM1.createTypedArrayList(hm3.CREATOR);
                parcelM1.recycle();
                if (arrayListCreateTypedArrayList != null) {
                    int size = arrayListCreateTypedArrayList.size();
                    int i = 0;
                    while (i < size) {
                        Object obj = arrayListCreateTypedArrayList.get(i);
                        i++;
                        hm3 hm3Var = (hm3) obj;
                        AdapterResponseInfo adapterResponseInfo = hm3Var != null ? new AdapterResponseInfo(hm3Var) : null;
                        if (adapterResponseInfo != null) {
                            this.b.add(adapterResponseInfo);
                        }
                    }
                }
            } catch (RemoteException e) {
                li3.d("Could not forward getAdapterResponseInfo to ResponseInfo.", e);
            }
        }
        y63 y63Var2 = this.a;
        if (y63Var2 == null) {
            return;
        }
        try {
            p63 p63Var2 = (p63) y63Var2;
            Parcel parcelM2 = p63Var2.m1(p63Var2.i1(), 4);
            hm3 hm3Var2 = (hm3) sq2.a(parcelM2, hm3.CREATOR);
            parcelM2.recycle();
            if (hm3Var2 != null) {
                this.c = new AdapterResponseInfo(hm3Var2);
            }
        } catch (RemoteException e2) {
            li3.d("Could not forward getLoadedAdapterResponse to ResponseInfo.", e2);
        }
    }

    public List<AdapterResponseInfo> getAdapterResponses() {
        return this.b;
    }

    public AdapterResponseInfo getLoadedAdapterResponseInfo() {
        return this.c;
    }

    public String getMediationAdapterClassName() {
        try {
            y63 y63Var = this.a;
            if (y63Var == null) {
                return null;
            }
            p63 p63Var = (p63) y63Var;
            Parcel parcelM1 = p63Var.m1(p63Var.i1(), 1);
            String string = parcelM1.readString();
            parcelM1.recycle();
            return string;
        } catch (RemoteException e) {
            li3.d("Could not forward getMediationAdapterClassName to ResponseInfo.", e);
            return null;
        }
    }

    public Bundle getResponseExtras() {
        try {
            y63 y63Var = this.a;
            if (y63Var != null) {
                p63 p63Var = (p63) y63Var;
                Parcel parcelM1 = p63Var.m1(p63Var.i1(), 5);
                Bundle bundle = (Bundle) sq2.a(parcelM1, Bundle.CREATOR);
                parcelM1.recycle();
                return bundle;
            }
        } catch (RemoteException e) {
            li3.d("Could not forward getResponseExtras to ResponseInfo.", e);
        }
        return new Bundle();
    }

    public String getResponseId() {
        try {
            y63 y63Var = this.a;
            if (y63Var == null) {
                return null;
            }
            p63 p63Var = (p63) y63Var;
            Parcel parcelM1 = p63Var.m1(p63Var.i1(), 2);
            String string = parcelM1.readString();
            parcelM1.recycle();
            return string;
        } catch (RemoteException e) {
            li3.d("Could not forward getResponseId to ResponseInfo.", e);
            return null;
        }
    }

    public final String toString() {
        try {
            return zzd().toString(2);
        } catch (JSONException unused) {
            return "Error forming toString output.";
        }
    }

    public final JSONObject zzd() throws JSONException {
        JSONObject jSONObject = new JSONObject();
        String responseId = getResponseId();
        if (responseId == null) {
            jSONObject.put("Response ID", "null");
        } else {
            jSONObject.put("Response ID", responseId);
        }
        String mediationAdapterClassName = getMediationAdapterClassName();
        if (mediationAdapterClassName == null) {
            jSONObject.put("Mediation Adapter Class Name", "null");
        } else {
            jSONObject.put("Mediation Adapter Class Name", mediationAdapterClassName);
        }
        JSONArray jSONArray = new JSONArray();
        ArrayList arrayList = this.b;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            jSONArray.put(((AdapterResponseInfo) obj).zzb());
        }
        jSONObject.put("Adapter Responses", jSONArray);
        AdapterResponseInfo adapterResponseInfo = this.c;
        if (adapterResponseInfo != null) {
            jSONObject.put("Loaded Adapter Response", adapterResponseInfo.zzb());
        }
        Bundle responseExtras = getResponseExtras();
        if (responseExtras != null) {
            jSONObject.put("Response Extras", is2.e.a.i(responseExtras));
        }
        return jSONObject;
    }
}
