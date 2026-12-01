package defpackage;

import java.io.Serializable;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class gk1 implements Serializable {
    public static final fk1 Companion = new fk1();
    public final Pattern a;

    public gk1(String str, hk1 hk1Var) {
        str.getClass();
        hk1Var.getClass();
        fk1 fk1Var = Companion;
        int i = hk1Var.a;
        fk1Var.getClass();
        Pattern patternCompile = Pattern.compile(str, (i & 2) != 0 ? i | 64 : i);
        patternCompile.getClass();
        this.a = patternCompile;
    }

    public final ao a(String str) {
        str.getClass();
        Matcher matcher = this.a.matcher(str);
        matcher.getClass();
        if (matcher.matches()) {
            return new ao(matcher, str);
        }
        return null;
    }

    public final String toString() {
        String string = this.a.toString();
        string.getClass();
        return string;
    }

    public gk1(String str) {
        str.getClass();
        Pattern patternCompile = Pattern.compile(str);
        patternCompile.getClass();
        this.a = patternCompile;
    }
}
