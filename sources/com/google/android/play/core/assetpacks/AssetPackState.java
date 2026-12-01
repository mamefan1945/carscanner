package com.google.android.play.core.assetpacks;

import android.os.Bundle;
import androidx.core.app.NotificationCompat;
import defpackage.dt2;
import defpackage.e03;
import defpackage.j23;
import defpackage.lv2;
import defpackage.u73;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class AssetPackState {
    public static lv2 a(Bundle bundle, String str, j23 j23Var, u73 u73Var, dt2 dt2Var) {
        double dDoubleValue;
        int iA = dt2Var.a(bundle.getInt(e03.I(NotificationCompat.CATEGORY_STATUS, str)));
        int i = bundle.getInt(e03.I("error_code", str));
        long j = bundle.getLong(e03.I("bytes_downloaded", str));
        long j2 = bundle.getLong(e03.I("total_bytes_to_download", str));
        synchronized (j23Var) {
            Double d = (Double) j23Var.a.get(str);
            dDoubleValue = d == null ? 0.0d : d.doubleValue();
        }
        long j3 = bundle.getLong(e03.I("pack_version", str));
        long j4 = bundle.getLong(e03.I("pack_base_version", str));
        int i2 = 1;
        if (iA == 4) {
            if (j4 != 0 && j4 != j3) {
                i2 = 2;
            }
            iA = 4;
        }
        return new lv2(str, iA, i, j, j2, (int) Math.rint(dDoubleValue * 100.0d), i2, bundle.getString(e03.I("pack_version_tag", str), String.valueOf(bundle.getInt("app_version_code"))), u73Var.a(str));
    }
}
