package defpackage;

import android.view.View;
import android.view.ViewGroup;
import androidx.collection.SparseArrayCompat;
import java.util.Iterator;
import java.util.NoSuchElementException;
import kotlin.jvm.internal.markers.KMappedMarker;
import kotlinx.serialization.descriptors.SerialDescriptor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class v implements Iterator, KMappedMarker {
    public final /* synthetic */ byte a;
    public int b;
    public final Object c;

    public v(SerialDescriptor serialDescriptor) {
        this.a = (byte) 3;
        this.c = serialDescriptor;
        this.b = serialDescriptor.getElementsCount();
    }

    @Override // java.util.Iterator
    public final boolean hasNext() {
        byte b = this.a;
        Object obj = this.c;
        switch (b) {
            case 0:
                return this.b < ((y) obj).d();
            case 1:
                return this.b < ((Object[]) obj).length;
            case 2:
                return ((Iterator) obj).hasNext();
            case 3:
                return this.b > 0;
            case 4:
                return this.b > 0;
            case 5:
                return this.b < ((SparseArrayCompat) obj).size();
            case 6:
                return this.b < ((byte[]) obj).length;
            case 7:
                return this.b < ((int[]) obj).length;
            case 8:
                return this.b < ((long[]) obj).length;
            case 9:
                return this.b < ((short[]) obj).length;
            default:
                return this.b < ((ViewGroup) obj).getChildCount();
        }
    }

    @Override // java.util.Iterator
    public final Object next() {
        byte b = this.a;
        Object obj = this.c;
        switch (b) {
            case 0:
                if (!hasNext()) {
                    kq0.p();
                    return null;
                }
                int i = this.b;
                this.b = i + 1;
                return ((y) obj).get(i);
            case 1:
                try {
                    int i2 = this.b;
                    this.b = i2 + 1;
                    return ((Object[]) obj)[i2];
                } catch (ArrayIndexOutOfBoundsException e) {
                    this.b--;
                    throw new NoSuchElementException(e.getMessage());
                }
            case 2:
                int i3 = this.b;
                this.b = i3 + 1;
                if (i3 >= 0) {
                    return new sk0(i3, ((Iterator) obj).next());
                }
                vo.q();
                throw null;
            case 3:
                SerialDescriptor serialDescriptor = (SerialDescriptor) obj;
                int elementsCount = serialDescriptor.getElementsCount();
                int i4 = this.b;
                this.b = i4 - 1;
                return serialDescriptor.getElementDescriptor(elementsCount - i4);
            case 4:
                f60 f60Var = (f60) obj;
                int i5 = f60Var.c;
                int i6 = this.b;
                this.b = i6 - 1;
                return f60Var.e[i5 - i6];
            case 5:
                int i7 = this.b;
                this.b = i7 + 1;
                return ((SparseArrayCompat) obj).valueAt(i7);
            case 6:
                int i8 = this.b;
                byte[] bArr = (byte[]) obj;
                if (i8 >= bArr.length) {
                    throw new NoSuchElementException(String.valueOf(i8));
                }
                this.b = i8 + 1;
                return new r72(bArr[i8]);
            case 7:
                int i9 = this.b;
                int[] iArr = (int[]) obj;
                if (i9 >= iArr.length) {
                    throw new NoSuchElementException(String.valueOf(i9));
                }
                this.b = i9 + 1;
                return new x72(iArr[i9]);
            case 8:
                int i10 = this.b;
                long[] jArr = (long[]) obj;
                if (i10 >= jArr.length) {
                    throw new NoSuchElementException(String.valueOf(i10));
                }
                this.b = i10 + 1;
                return new d82(jArr[i10]);
            case 9:
                int i11 = this.b;
                short[] sArr = (short[]) obj;
                if (i11 >= sArr.length) {
                    throw new NoSuchElementException(String.valueOf(i11));
                }
                this.b = i11 + 1;
                return new k82(sArr[i11]);
            default:
                int i12 = this.b;
                this.b = i12 + 1;
                View childAt = ((ViewGroup) obj).getChildAt(i12);
                if (childAt != null) {
                    return childAt;
                }
                throw new IndexOutOfBoundsException();
        }
    }

    @Override // java.util.Iterator
    public final void remove() {
        switch (this.a) {
            case 0:
                throw new UnsupportedOperationException("Operation is not supported for read-only collection");
            case 1:
                throw new UnsupportedOperationException("Operation is not supported for read-only collection");
            case 2:
                throw new UnsupportedOperationException("Operation is not supported for read-only collection");
            case 3:
                throw new UnsupportedOperationException("Operation is not supported for read-only collection");
            case 4:
                throw new UnsupportedOperationException("Operation is not supported for read-only collection");
            case 5:
                throw new UnsupportedOperationException("Operation is not supported for read-only collection");
            case 6:
                throw new UnsupportedOperationException("Operation is not supported for read-only collection");
            case 7:
                throw new UnsupportedOperationException("Operation is not supported for read-only collection");
            case 8:
                throw new UnsupportedOperationException("Operation is not supported for read-only collection");
            case 9:
                throw new UnsupportedOperationException("Operation is not supported for read-only collection");
            default:
                ViewGroup viewGroup = (ViewGroup) this.c;
                int i = this.b - 1;
                this.b = i;
                viewGroup.removeViewAt(i);
                return;
        }
    }

    public v(Iterator it) {
        this.a = (byte) 2;
        it.getClass();
        this.c = it;
    }

    public /* synthetic */ v(Object obj, byte b) {
        this.a = b;
        this.c = obj;
    }

    public v(f60 f60Var) {
        this.a = (byte) 4;
        this.c = f60Var;
        this.b = f60Var.c;
    }
}
