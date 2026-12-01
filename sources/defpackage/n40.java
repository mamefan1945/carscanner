package defpackage;

import android.text.InputFilter;
import android.text.method.PasswordTransformationMethod;
import android.text.method.TransformationMethod;
import android.util.SparseArray;
import android.widget.TextView;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class n40 extends pw2 {
    public final TextView g;
    public final h40 h;
    public boolean i = true;

    public n40(TextView textView) {
        this.g = textView;
        this.h = new h40(textView);
    }

    @Override // defpackage.pw2
    public final InputFilter[] d(InputFilter[] inputFilterArr) {
        if (!this.i) {
            SparseArray sparseArray = new SparseArray(1);
            for (int i = 0; i < inputFilterArr.length; i++) {
                InputFilter inputFilter = inputFilterArr[i];
                if (inputFilter instanceof h40) {
                    sparseArray.put(i, inputFilter);
                }
            }
            if (sparseArray.size() == 0) {
                return inputFilterArr;
            }
            int length = inputFilterArr.length;
            InputFilter[] inputFilterArr2 = new InputFilter[inputFilterArr.length - sparseArray.size()];
            int i2 = 0;
            for (int i3 = 0; i3 < length; i3++) {
                if (sparseArray.indexOfKey(i3) < 0) {
                    inputFilterArr2[i2] = inputFilterArr[i3];
                    i2++;
                }
            }
            return inputFilterArr2;
        }
        int length2 = inputFilterArr.length;
        int i4 = 0;
        while (true) {
            h40 h40Var = this.h;
            if (i4 >= length2) {
                InputFilter[] inputFilterArr3 = new InputFilter[inputFilterArr.length + 1];
                System.arraycopy(inputFilterArr, 0, inputFilterArr3, 0, length2);
                inputFilterArr3[length2] = h40Var;
                return inputFilterArr3;
            }
            if (inputFilterArr[i4] == h40Var) {
                return inputFilterArr;
            }
            i4++;
        }
    }

    @Override // defpackage.pw2
    public final boolean f() {
        return this.i;
    }

    @Override // defpackage.pw2
    public final void j(boolean z) {
        if (z) {
            p();
        }
    }

    @Override // defpackage.pw2
    public final void k(boolean z) {
        this.i = z;
        p();
        TextView textView = this.g;
        textView.setFilters(d(textView.getFilters()));
    }

    @Override // defpackage.pw2
    public final void p() {
        TextView textView = this.g;
        textView.setTransformationMethod(q(textView.getTransformationMethod()));
    }

    @Override // defpackage.pw2
    public final TransformationMethod q(TransformationMethod transformationMethod) {
        if (this.i) {
            return ((transformationMethod instanceof r40) || (transformationMethod instanceof PasswordTransformationMethod)) ? transformationMethod : new r40(transformationMethod);
        }
        return transformationMethod instanceof r40 ? ((r40) transformationMethod).a : transformationMethod;
    }
}
