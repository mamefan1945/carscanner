package androidx.window.embedding;

import android.content.ComponentName;
import defpackage.jj1;
import defpackage.p5;
import defpackage.ty1;
import java.util.HashSet;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class p {
    public static final p INSTANCE = new p();

    public static void a(HashSet hashSet, EmbeddingRule embeddingRule) {
        String tag = embeddingRule.getTag();
        Iterator it = hashSet.iterator();
        while (it.hasNext()) {
            EmbeddingRule embeddingRule2 = (EmbeddingRule) it.next();
            if (tag != null && tag.equals(embeddingRule2.getTag())) {
                p5.l("Duplicated tag: ", tag, " for ", embeddingRule, ". The tag must be unique in XML rule definition.");
                return;
            }
        }
        hashSet.add(embeddingRule);
    }

    public static ComponentName b(String str, String str2) {
        if (str2 == null || str2.length() == 0) {
            jj1.h("Activity name must not be null");
            return null;
        }
        String string = str2.toString();
        if (string.charAt(0) == '.') {
            return new ComponentName(str, str.concat(string));
        }
        int iW = ty1.w(string, '/', 0, 6);
        if (iW > 0) {
            str = string.substring(0, iW);
            string = string.substring(iW + 1);
        }
        if (string.equals("*") || ty1.w(string, '.', 0, 6) >= 0) {
            return new ComponentName(str, string);
        }
        return new ComponentName(str, str + '.' + string);
    }
}
