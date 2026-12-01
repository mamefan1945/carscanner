package defpackage;

import androidx.constraintlayout.core.ArrayRow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class gc1 implements fc1 {
    public final /* synthetic */ byte a;
    public final Object[] b;
    public int c;

    public gc1(int i) {
        this.a = (byte) 0;
        if (i > 0) {
            this.b = new Object[i];
        } else {
            jj1.h("The max pool size must be > 0");
            throw null;
        }
    }

    @Override // defpackage.fc1
    public boolean a(Object obj) {
        obj.getClass();
        int i = this.c;
        int i2 = 0;
        while (true) {
            Object[] objArr = this.b;
            if (i2 >= i) {
                int i3 = this.c;
                if (i3 >= objArr.length) {
                    return false;
                }
                objArr[i3] = obj;
                this.c = i3 + 1;
                return true;
            }
            if (objArr[i2] == obj) {
                my1.k("Already in the pool!");
                return false;
            }
            i2++;
        }
    }

    @Override // defpackage.fc1
    public Object b() {
        byte b = this.a;
        Object[] objArr = this.b;
        switch (b) {
            case 0:
                int i = this.c;
                if (i <= 0) {
                    return null;
                }
                int i2 = i - 1;
                Object obj = objArr[i2];
                obj.getClass();
                objArr[i2] = null;
                this.c--;
                return obj;
            default:
                int i3 = this.c;
                if (i3 <= 0) {
                    return null;
                }
                int i4 = i3 - 1;
                Object obj2 = objArr[i4];
                objArr[i4] = null;
                this.c = i4;
                return obj2;
        }
    }

    public void c(ArrayRow arrayRow) {
        int i = this.c;
        Object[] objArr = this.b;
        if (i < objArr.length) {
            objArr[i] = arrayRow;
            this.c = i + 1;
        }
    }

    public gc1() {
        this.a = (byte) 1;
        this.b = new Object[256];
    }
}
