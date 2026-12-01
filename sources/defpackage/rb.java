package defpackage;

import com.google.android.play.core.tasks.zzj;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class rb extends zzj {
    public final int a;

    /* JADX WARN: Illegal instructions before constructor call */
    public rb(int i) {
        String string;
        Integer numValueOf = Integer.valueOf(i);
        HashMap map = ll2.a;
        Integer numValueOf2 = Integer.valueOf(i);
        if (map.containsKey(numValueOf2)) {
            String str = (String) map.get(numValueOf2);
            String str2 = (String) ll2.b.get(numValueOf2);
            StringBuilder sb = new StringBuilder(String.valueOf(str).length() + 113 + String.valueOf(str2).length());
            sb.append(str);
            sb.append(" (https://developer.android.com/reference/com/google/android/play/core/assetpacks/model/AssetPackErrorCode.html#");
            sb.append(str2);
            sb.append(")");
            string = sb.toString();
        } else {
            string = "";
        }
        super(String.format("Asset Pack Download Error(%d): %s", numValueOf, string));
        if (i != 0) {
            this.a = i;
        } else {
            jj1.h("errorCode should not be 0.");
            throw null;
        }
    }

    @Override // com.google.android.play.core.tasks.zzj
    public final int getErrorCode() {
        return this.a;
    }
}
