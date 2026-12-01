package androidx.core.content.pm;

import android.content.pm.PackageInfo;
import android.content.pm.PackageManager;
import android.content.pm.Signature;
import android.content.pm.SigningInfo;
import android.os.Build;
import defpackage.b2;
import defpackage.cs;
import defpackage.jj1;
import defpackage.l2;
import defpackage.oc1;
import defpackage.v20;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.util.Arrays;
import java.util.Collections;
import java.util.Iterator;
import java.util.List;
import java.util.Map;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class PackageInfoCompat {
    private PackageInfoCompat() {
    }

    public static long getLongVersionCode(PackageInfo packageInfo) {
        return Build.VERSION.SDK_INT >= 28 ? l2.i(packageInfo) : packageInfo.versionCode;
    }

    public static List<Signature> getSignatures(PackageManager packageManager, String str) {
        Signature[] signatureArrF;
        if (Build.VERSION.SDK_INT >= 28) {
            SigningInfo signingInfo = packageManager.getPackageInfo(str, 134217728).signingInfo;
            signatureArrF = l2.z(signingInfo) ? l2.f(signingInfo) : l2.u(signingInfo);
        } else {
            signatureArrF = packageManager.getPackageInfo(str, 64).signatures;
        }
        return signatureArrF == null ? Collections.EMPTY_LIST : Arrays.asList(signatureArrF);
    }

    public static boolean hasSignatures(PackageManager packageManager, String str, Map<byte[], Integer> map, boolean z) {
        byte[][] bArr;
        if (!map.isEmpty()) {
            Set<byte[]> setKeySet = map.keySet();
            for (byte[] bArr2 : setKeySet) {
                if (bArr2 == null) {
                    jj1.h(b2.p("Cert byte array cannot be null when verifying ", str));
                    return false;
                }
                Integer num = map.get(bArr2);
                if (num == null) {
                    jj1.h(b2.p("Type must be specified for cert when verifying ", str));
                    return false;
                }
                int iIntValue = num.intValue();
                if (iIntValue != 0 && iIntValue != 1) {
                    cs.i("Unsupported certificate type ", num, " when verifying ", str);
                    return false;
                }
            }
            List<Signature> signatures = getSignatures(packageManager, str);
            if (!z && Build.VERSION.SDK_INT >= 28) {
                for (byte[] bArr3 : setKeySet) {
                    if (!l2.A(packageManager, str, bArr3, map.get(bArr3).intValue())) {
                    }
                }
                return true;
            }
            if (signatures.size() != 0 && map.size() <= signatures.size() && (!z || map.size() == signatures.size())) {
                if (map.containsValue(1)) {
                    bArr = new byte[signatures.size()][];
                    for (int i = 0; i < signatures.size(); i++) {
                        try {
                            bArr[i] = MessageDigest.getInstance("SHA256").digest(signatures.get(i).toByteArray());
                        } catch (NoSuchAlgorithmException e) {
                            oc1.g("Device doesn't support SHA256 cert checking", e);
                            return false;
                        }
                    }
                } else {
                    bArr = null;
                }
                Iterator<byte[]> it = setKeySet.iterator();
                if (it.hasNext()) {
                    byte[] next = it.next();
                    Integer num2 = map.get(next);
                    int iIntValue2 = num2.intValue();
                    if (iIntValue2 != 0) {
                        if (iIntValue2 != 1) {
                            v20.k(num2, "Unsupported certificate type ");
                            return false;
                        }
                        for (byte[] bArr4 : bArr) {
                            if (Arrays.equals(next, bArr4)) {
                                return true;
                            }
                        }
                    } else if (signatures.contains(new Signature(next))) {
                        return true;
                    }
                }
            }
        }
        return false;
    }
}
