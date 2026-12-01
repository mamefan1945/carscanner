package com.google.android.gms.ads;

import android.os.Bundle;
import defpackage.hm3;
import defpackage.j73;
import org.json.JSONException;
import org.json.JSONObject;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AdapterResponseInfo {
    public final hm3 a;
    public final AdError b;

    public AdapterResponseInfo(hm3 hm3Var) {
        this.a = hm3Var;
        j73 j73Var = hm3Var.zzc;
        this.b = j73Var == null ? null : j73Var.a();
    }

    public AdError getAdError() {
        return this.b;
    }

    public String getAdSourceId() {
        return this.a.zzf;
    }

    public String getAdSourceInstanceId() {
        return this.a.zzh;
    }

    public String getAdSourceInstanceName() {
        return this.a.zzg;
    }

    public String getAdSourceName() {
        return this.a.zze;
    }

    public String getAdapterClassName() {
        return this.a.zza;
    }

    public Bundle getCredentials() {
        return this.a.zzd;
    }

    public long getLatencyMillis() {
        return this.a.zzb;
    }

    public final String toString() {
        try {
            return zzb().toString(2);
        } catch (JSONException unused) {
            return "Error forming toString output.";
        }
    }

    public final JSONObject zzb() throws JSONException {
        JSONObject jSONObject = new JSONObject();
        hm3 hm3Var = this.a;
        jSONObject.put("Adapter", hm3Var.zza);
        jSONObject.put("Latency", hm3Var.zzb);
        String adSourceName = getAdSourceName();
        if (adSourceName == null) {
            jSONObject.put("Ad Source Name", "null");
        } else {
            jSONObject.put("Ad Source Name", adSourceName);
        }
        String adSourceId = getAdSourceId();
        if (adSourceId == null) {
            jSONObject.put("Ad Source ID", "null");
        } else {
            jSONObject.put("Ad Source ID", adSourceId);
        }
        String adSourceInstanceName = getAdSourceInstanceName();
        if (adSourceInstanceName == null) {
            jSONObject.put("Ad Source Instance Name", "null");
        } else {
            jSONObject.put("Ad Source Instance Name", adSourceInstanceName);
        }
        String adSourceInstanceId = getAdSourceInstanceId();
        if (adSourceInstanceId == null) {
            jSONObject.put("Ad Source Instance ID", "null");
        } else {
            jSONObject.put("Ad Source Instance ID", adSourceInstanceId);
        }
        JSONObject jSONObject2 = new JSONObject();
        for (String str : hm3Var.zzd.keySet()) {
            jSONObject2.put(str, hm3Var.zzd.get(str));
        }
        jSONObject.put("Credentials", jSONObject2);
        AdError adError = this.b;
        if (adError == null) {
            jSONObject.put("Ad Error", "null");
            return jSONObject;
        }
        jSONObject.put("Ad Error", adError.zzb());
        return jSONObject;
    }
}
