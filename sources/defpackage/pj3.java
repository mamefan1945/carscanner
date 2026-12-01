package defpackage;

import android.content.Context;
import android.os.Bundle;
import com.google.ads.mediation.admob.AdMobAdapter;
import com.google.android.gms.ads.RequestConfiguration;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.List;
import java.util.Set;
import java.util.StringTokenizer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class pj3 {
    public static final pj3 zza = new pj3();

    /* JADX WARN: Code duplicated, block: B:42:0x00d2  */
    public static oh3 a(Context context, j83 j83Var) {
        String str;
        String className;
        String str2 = j83Var.a;
        Bundle bundle = j83Var.d;
        Set set = j83Var.c;
        List listUnmodifiableList = !set.isEmpty() ? Collections.unmodifiableList(new ArrayList(set)) : null;
        boolean zA = j83Var.a(context);
        Bundle bundle2 = bundle.getBundle(AdMobAdapter.class.getName());
        Context applicationContext = context.getApplicationContext();
        if (applicationContext != null) {
            String packageName = applicationContext.getPackageName();
            ea3 ea3Var = is2.e.a;
            StackTraceElement[] stackTrace = Thread.currentThread().getStackTrace();
            int i = 0;
            while (true) {
                int i2 = i + 1;
                if (i2 >= stackTrace.length) {
                    className = null;
                    break;
                }
                StackTraceElement stackTraceElement = stackTrace[i];
                String className2 = stackTraceElement.getClassName();
                if ("loadAd".equalsIgnoreCase(stackTraceElement.getMethodName()) && (ea3.a.equalsIgnoreCase(className2) || ea3.b.equalsIgnoreCase(className2) || ea3.c.equalsIgnoreCase(className2) || ea3.d.equalsIgnoreCase(className2) || ea3.e.equalsIgnoreCase(className2) || ea3.f.equalsIgnoreCase(className2))) {
                    className = stackTrace[i2].getClassName();
                    break;
                }
                i = i2;
            }
            if (packageName != null) {
                StringTokenizer stringTokenizer = new StringTokenizer(packageName, ".");
                StringBuilder sb = new StringBuilder();
                if (stringTokenizer.hasMoreElements()) {
                    sb.append(stringTokenizer.nextToken());
                    for (int i3 = 2; i3 > 0 && stringTokenizer.hasMoreElements(); i3--) {
                        sb.append(".");
                        sb.append(stringTokenizer.nextToken());
                    }
                    packageName = sb.toString();
                }
                if (className == null || className.contains(packageName)) {
                    className = null;
                }
            } else {
                className = null;
            }
            str = className;
        } else {
            str = null;
        }
        boolean z = j83Var.j;
        RequestConfiguration requestConfiguration = s93.e().i;
        return new oh3(8, -1L, bundle2, -1, listUnmodifiableList, zA, Math.max(j83Var.f, requestConfiguration.getTagForChildDirectedTreatment()), false, null, null, null, str2, bundle, j83Var.h, Collections.unmodifiableList(new ArrayList(j83Var.i)), j83Var.e, str, z, null, requestConfiguration.getTagForUnderAgeOfConsent(), (String) Collections.max(Arrays.asList(null, requestConfiguration.getMaxAdContentRating()), new u6((byte) 12)), new ArrayList(j83Var.b), j83Var.l, j83Var.k, requestConfiguration.getPublisherPrivacyPersonalizationState().getValue(), j83Var.m);
    }
}
