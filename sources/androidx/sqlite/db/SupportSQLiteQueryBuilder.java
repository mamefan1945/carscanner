package androidx.sqlite.db;

import defpackage.jj1;
import defpackage.p5;
import java.util.regex.Pattern;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class SupportSQLiteQueryBuilder {
    public static final Companion Companion = new Companion(0);
    public static final Pattern j = Pattern.compile("\\s*\\d+\\s*(,\\s*\\d+\\s*)?");
    public final String a;
    public boolean b;
    public String[] c;
    public String d;
    public Object[] e;
    public String f;
    public String g;
    public String h;
    public String i;

    public SupportSQLiteQueryBuilder(String str) {
        this.a = str;
    }

    public static void a(StringBuilder sb, String str, String str2) {
        if (str2 == null || str2.length() == 0) {
            return;
        }
        sb.append(str);
        sb.append(str2);
    }

    public static final SupportSQLiteQueryBuilder builder(String str) {
        return Companion.builder(str);
    }

    public final SupportSQLiteQueryBuilder columns(String[] strArr) {
        this.c = strArr;
        return this;
    }

    public final SupportSQLiteQuery create() {
        String str;
        String str2 = this.f;
        if ((str2 == null || str2.length() == 0) && (str = this.g) != null && str.length() != 0) {
            jj1.h("HAVING clauses are only permitted when using a groupBy clause");
            return null;
        }
        StringBuilder sb = new StringBuilder(120);
        sb.append("SELECT ");
        if (this.b) {
            sb.append("DISTINCT ");
        }
        String[] strArr = this.c;
        if (strArr == null || strArr.length == 0) {
            sb.append("* ");
        } else {
            int length = strArr.length;
            for (int i = 0; i < length; i++) {
                String str3 = strArr[i];
                if (i > 0) {
                    sb.append(", ");
                }
                sb.append(str3);
            }
            sb.append(' ');
        }
        sb.append("FROM ");
        sb.append(this.a);
        a(sb, " WHERE ", this.d);
        a(sb, " GROUP BY ", this.f);
        a(sb, " HAVING ", this.g);
        a(sb, " ORDER BY ", this.h);
        a(sb, " LIMIT ", this.i);
        return new SimpleSQLiteQuery(sb.toString(), this.e);
    }

    public final SupportSQLiteQueryBuilder distinct() {
        this.b = true;
        return this;
    }

    public final SupportSQLiteQueryBuilder groupBy(String str) {
        this.f = str;
        return this;
    }

    public final SupportSQLiteQueryBuilder having(String str) {
        this.g = str;
        return this;
    }

    public final SupportSQLiteQueryBuilder limit(String str) {
        str.getClass();
        boolean zMatches = j.matcher(str).matches();
        if (str.length() == 0 || zMatches) {
            this.i = str;
            return this;
        }
        p5.i("invalid LIMIT clauses:".concat(str));
        return null;
    }

    public final SupportSQLiteQueryBuilder orderBy(String str) {
        this.h = str;
        return this;
    }

    public final SupportSQLiteQueryBuilder selection(String str, Object[] objArr) {
        this.d = str;
        this.e = objArr;
        return this;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        public final SupportSQLiteQueryBuilder builder(String str) {
            str.getClass();
            return new SupportSQLiteQueryBuilder(str);
        }

        private Companion() {
        }
    }
}
