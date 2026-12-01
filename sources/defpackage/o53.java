package defpackage;

import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class o53 implements Iterator {
    public final /* synthetic */ byte a;
    public String b;
    public byte c = 2;
    public int d = 0;
    public int e = Integer.MAX_VALUE;
    public final CharSequence f;

    public /* synthetic */ o53(CharSequence charSequence, byte b) {
        this.a = b;
        this.f = charSequence;
    }

    @Override // java.util.Iterator
    public final boolean hasNext() {
        int i;
        int length;
        String string = null;
        switch (this.a) {
            case 0:
                byte b = this.c;
                if (b == 4) {
                    throw new IllegalStateException();
                }
                int i2 = b - 1;
                if (b == 0) {
                    throw null;
                }
                if (i2 == 0) {
                    return true;
                }
                if (i2 != 2) {
                    this.c = (byte) 4;
                    String str = (String) this.f;
                    int i3 = this.d;
                    while (true) {
                        int length2 = this.d;
                        if (length2 != -1) {
                            int length3 = str.length();
                            pl0.Q(length2, length3);
                            while (true) {
                                if (length2 >= length3) {
                                    length2 = -1;
                                } else if (str.charAt(length2) != ',') {
                                    length2++;
                                }
                            }
                            if (length2 == -1) {
                                length2 = str.length();
                                this.d = -1;
                                i = -1;
                            } else {
                                i = length2 + 1;
                                this.d = i;
                            }
                            if (i == i3) {
                                int i4 = i + 1;
                                this.d = i4;
                                if (i4 > str.length()) {
                                    this.d = -1;
                                }
                            } else {
                                if (i3 < length2) {
                                    str.charAt(i3);
                                }
                                if (i3 < length2) {
                                    str.charAt(length2 - 1);
                                }
                                int i5 = this.e;
                                if (i5 == 1) {
                                    length2 = str.length();
                                    this.d = -1;
                                    if (length2 > i3) {
                                        str.charAt(length2 - 1);
                                    }
                                } else {
                                    this.e = i5 - 1;
                                }
                                string = str.subSequence(i3, length2).toString();
                            }
                        } else {
                            this.c = (byte) 3;
                        }
                    }
                    this.b = string;
                    if (this.c != 3) {
                        this.c = (byte) 1;
                        return true;
                    }
                }
                return false;
            default:
                byte b2 = this.c;
                if (b2 == 4) {
                    throw new IllegalStateException();
                }
                int i6 = b2 - 1;
                if (b2 == 0) {
                    throw null;
                }
                if (i6 == 0) {
                    return true;
                }
                if (i6 != 2) {
                    this.c = (byte) 4;
                    int i7 = this.d;
                    while (true) {
                        int i8 = this.d;
                        if (i8 != -1) {
                            int i9 = i8 + 4000;
                            CharSequence charSequence = this.f;
                            if (i9 >= charSequence.length()) {
                                i9 = -1;
                            }
                            if (i9 == -1) {
                                int length4 = charSequence.length();
                                this.d = -1;
                                length = length4;
                                i9 = -1;
                            } else {
                                this.d = i9;
                                length = i9;
                            }
                            if (i9 == i7) {
                                int i10 = i9 + 1;
                                this.d = i10;
                                if (i10 > charSequence.length()) {
                                    this.d = -1;
                                }
                            } else {
                                if (i7 < length) {
                                    charSequence.charAt(i7);
                                }
                                if (i7 < length) {
                                    charSequence.charAt(length - 1);
                                }
                                int i11 = this.e;
                                if (i11 == 1) {
                                    length = charSequence.length();
                                    this.d = -1;
                                    if (length > i7) {
                                        charSequence.charAt(length - 1);
                                    }
                                } else {
                                    this.e = i11 - 1;
                                }
                                string = charSequence.subSequence(i7, length).toString();
                            }
                        } else {
                            this.c = (byte) 3;
                        }
                    }
                    this.b = string;
                    if (this.c != 3) {
                        this.c = (byte) 1;
                        return true;
                    }
                }
                return false;
        }
    }

    @Override // java.util.Iterator
    public final Object next() {
        switch (this.a) {
            case 0:
                if (!hasNext()) {
                    kq0.p();
                    return null;
                }
                this.c = (byte) 2;
                String str = this.b;
                this.b = null;
                return str;
            default:
                if (!hasNext()) {
                    kq0.p();
                    return null;
                }
                this.c = (byte) 2;
                String str2 = this.b;
                this.b = null;
                return str2;
        }
    }

    @Override // java.util.Iterator
    public final void remove() {
        switch (this.a) {
            case 0:
                throw new UnsupportedOperationException();
            default:
                throw new UnsupportedOperationException();
        }
    }
}
