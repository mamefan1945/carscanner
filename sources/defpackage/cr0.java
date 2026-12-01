package defpackage;

import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.shaded.protobuf.LazyStringArrayList;
import java.util.AbstractList;
import java.util.ArrayList;
import java.util.Collection;
import java.util.Objects;
import java.util.RandomAccess;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class cr0 extends AbstractList implements RandomAccess {
    public final /* synthetic */ byte a;
    public final AbstractList b;

    public cr0(ArrayList arrayList) {
        this.a = (byte) 2;
        Objects.requireNonNull(arrayList);
        this.b = arrayList;
    }

    @Override // java.util.AbstractList, java.util.List
    public final void add(int i, Object obj) {
        byte b = this.a;
        AbstractList abstractList = this.b;
        switch (b) {
            case 0:
                ((LazyStringArrayList) abstractList).add(i, (byte[]) obj);
                ((AbstractList) this).modCount++;
                break;
            case 1:
                ((LazyStringArrayList) abstractList).add(i, (ByteString) obj);
                ((AbstractList) this).modCount++;
                break;
            default:
                ArrayList arrayList = (ArrayList) abstractList;
                if (obj == null) {
                    cs.h("Element must be non-null");
                } else {
                    arrayList.add(i, obj);
                }
                break;
        }
    }

    @Override // java.util.AbstractList, java.util.AbstractCollection, java.util.Collection, java.util.List
    public void clear() {
        switch (this.a) {
            case 2:
                ((ArrayList) this.b).clear();
                break;
            default:
                super.clear();
                break;
        }
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public boolean contains(Object obj) {
        switch (this.a) {
            case 2:
                return ((ArrayList) this.b).contains(obj);
            default:
                return super.contains(obj);
        }
    }

    @Override // java.util.AbstractList, java.util.Collection, java.util.List
    public boolean equals(Object obj) {
        switch (this.a) {
            case 2:
                return ((ArrayList) this.b).equals(obj);
            default:
                return super.equals(obj);
        }
    }

    @Override // java.util.AbstractList, java.util.List
    public final Object get(int i) {
        byte b = this.a;
        AbstractList abstractList = this.b;
        switch (b) {
            case 0:
                return ((LazyStringArrayList) abstractList).getByteArray(i);
            case 1:
                return ((LazyStringArrayList) abstractList).getByteString(i);
            default:
                return ((ArrayList) abstractList).get(i);
        }
    }

    @Override // java.util.AbstractList, java.util.Collection, java.util.List
    public int hashCode() {
        switch (this.a) {
            case 2:
                return ((ArrayList) this.b).hashCode();
            default:
                return super.hashCode();
        }
    }

    @Override // java.util.AbstractList, java.util.List
    public int indexOf(Object obj) {
        switch (this.a) {
            case 2:
                return ((ArrayList) this.b).indexOf(obj);
            default:
                return super.indexOf(obj);
        }
    }

    @Override // java.util.AbstractList, java.util.List
    public int lastIndexOf(Object obj) {
        switch (this.a) {
            case 2:
                return ((ArrayList) this.b).lastIndexOf(obj);
            default:
                return super.lastIndexOf(obj);
        }
    }

    @Override // java.util.AbstractList, java.util.List
    public final Object remove(int i) {
        byte b = this.a;
        AbstractList abstractList = this.b;
        switch (b) {
            case 0:
                String strRemove = ((LazyStringArrayList) abstractList).remove(i);
                ((AbstractList) this).modCount++;
                return LazyStringArrayList.f(strRemove);
            case 1:
                String strRemove2 = ((LazyStringArrayList) abstractList).remove(i);
                ((AbstractList) this).modCount++;
                return LazyStringArrayList.g(strRemove2);
            default:
                return ((ArrayList) abstractList).remove(i);
        }
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public boolean removeAll(Collection collection) {
        switch (this.a) {
            case 2:
                return ((ArrayList) this.b).removeAll(collection);
            default:
                return super.removeAll(collection);
        }
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public boolean retainAll(Collection collection) {
        switch (this.a) {
            case 2:
                return ((ArrayList) this.b).retainAll(collection);
            default:
                return super.retainAll(collection);
        }
    }

    @Override // java.util.AbstractList, java.util.List
    public final Object set(int i, Object obj) {
        byte b = this.a;
        AbstractList abstractList = this.b;
        switch (b) {
            case 0:
                LazyStringArrayList lazyStringArrayList = (LazyStringArrayList) abstractList;
                LazyStringArrayList lazyStringArrayList2 = LazyStringArrayList.c;
                lazyStringArrayList.ensureIsMutable();
                Object obj2 = lazyStringArrayList.b.set(i, (byte[]) obj);
                ((AbstractList) this).modCount++;
                return LazyStringArrayList.f(obj2);
            case 1:
                LazyStringArrayList lazyStringArrayList3 = (LazyStringArrayList) abstractList;
                LazyStringArrayList lazyStringArrayList4 = LazyStringArrayList.c;
                lazyStringArrayList3.ensureIsMutable();
                Object obj3 = lazyStringArrayList3.b.set(i, (ByteString) obj);
                ((AbstractList) this).modCount++;
                return LazyStringArrayList.g(obj3);
            default:
                ArrayList arrayList = (ArrayList) abstractList;
                if (obj != null) {
                    return arrayList.set(i, obj);
                }
                cs.h("Element must be non-null");
                return null;
        }
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public final int size() {
        byte b = this.a;
        AbstractList abstractList = this.b;
        switch (b) {
            case 0:
                return ((LazyStringArrayList) abstractList).size();
            case 1:
                return ((LazyStringArrayList) abstractList).size();
            default:
                return ((ArrayList) abstractList).size();
        }
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public Object[] toArray() {
        switch (this.a) {
            case 2:
                return ((ArrayList) this.b).toArray();
            default:
                return super.toArray();
        }
    }

    public /* synthetic */ cr0(LazyStringArrayList lazyStringArrayList, byte b) {
        this.a = b;
        this.b = lazyStringArrayList;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public Object[] toArray(Object[] objArr) {
        switch (this.a) {
            case 2:
                return ((ArrayList) this.b).toArray(objArr);
            default:
                return super.toArray(objArr);
        }
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public boolean remove(Object obj) {
        switch (this.a) {
            case 2:
                return ((ArrayList) this.b).remove(obj);
            default:
                return super.remove(obj);
        }
    }
}
