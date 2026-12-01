package androidx.constraintlayout.core.parser;

import defpackage.pi;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class CLToken extends CLElement {
    public int c;
    public pi d;
    public final char[] e;
    public final char[] f;
    public final char[] g;

    public CLToken(char[] cArr) {
        super(cArr);
        this.c = 0;
        this.d = pi.UNKNOWN;
        this.e = new char[]{'t', 'r', 'u', 'e'};
        this.f = new char[]{'f', 'a', 'l', 's', 'e'};
        this.g = new char[]{'n', 'u', 'l', 'l'};
    }

    public static CLElement allocate(char[] cArr) {
        return new CLToken(cArr);
    }

    public boolean getBoolean() throws CLParsingException {
        pi piVar = this.d;
        if (piVar == pi.TRUE) {
            return true;
        }
        if (piVar == pi.FALSE) {
            return false;
        }
        throw new CLParsingException("this token is not a boolean: <" + content() + ">", this);
    }

    public pi getType() {
        return this.d;
    }

    public boolean isNull() throws CLParsingException {
        if (this.d == pi.NULL) {
            return true;
        }
        throw new CLParsingException("this token is not a null: <" + content() + ">", this);
    }

    @Override // androidx.constraintlayout.core.parser.CLElement
    public final String toFormattedJSON(int i, int i2) {
        StringBuilder sb = new StringBuilder();
        addIndent(sb, i);
        sb.append(content());
        return sb.toString();
    }

    @Override // androidx.constraintlayout.core.parser.CLElement
    public final String toJSON() {
        return content();
    }

    public boolean validate(char c, long j) {
        int iOrdinal = this.d.ordinal();
        char[] cArr = this.e;
        char[] cArr2 = this.f;
        char[] cArr3 = this.g;
        boolean z = false;
        if (iOrdinal == 0) {
            int i = this.c;
            if (cArr[i] == c) {
                this.d = pi.TRUE;
            } else if (cArr2[i] == c) {
                this.d = pi.FALSE;
            } else if (cArr3[i] == c) {
                this.d = pi.NULL;
            }
            z = true;
        } else if (iOrdinal == 1) {
            int i2 = this.c;
            z = cArr[i2] == c;
            if (z && i2 + 1 == cArr.length) {
                setEnd(j);
            }
        } else if (iOrdinal == 2) {
            int i3 = this.c;
            z = cArr2[i3] == c;
            if (z && i3 + 1 == cArr2.length) {
                setEnd(j);
            }
        } else if (iOrdinal == 3) {
            int i4 = this.c;
            z = cArr3[i4] == c;
            if (z && i4 + 1 == cArr3.length) {
                setEnd(j);
            }
        }
        this.c++;
        return z;
    }
}
