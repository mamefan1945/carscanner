package androidx.car.app.model;

import defpackage.b2;
import defpackage.jj1;
import defpackage.my1;
import defpackage.to;
import defpackage.yj;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@yj
public final class ItemList {
    private final List<Item> mItems;
    private final CarText mNoItemsMessage;
    private final OnItemVisibilityChangedDelegate mOnItemVisibilityChangedDelegate;
    private final OnSelectedDelegate mOnSelectedDelegate;
    private final int mSelectedIndex;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnItemVisibilityChangedListener {
        void onItemVisibilityChanged(int i, int i2);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnSelectedListener {
        void onSelected(int i);
    }

    public ItemList(Builder builder) {
        this.mSelectedIndex = builder.b;
        this.mItems = to.a(builder.a);
        this.mNoItemsMessage = builder.e;
        this.mOnSelectedDelegate = builder.c;
        this.mOnItemVisibilityChangedDelegate = builder.d;
    }

    public static OnClickDelegate getOnClickDelegate(Item item) {
        if (item instanceof Row) {
            return ((Row) item).getOnClickDelegate();
        }
        if (item instanceof GridItem) {
            return ((GridItem) item).getOnClickDelegate();
        }
        return null;
    }

    public static Toggle getToggle(Item item) {
        if (item instanceof Row) {
            return ((Row) item).getToggle();
        }
        return null;
    }

    public boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof ItemList)) {
            return false;
        }
        ItemList itemList = (ItemList) obj;
        if (this.mSelectedIndex == itemList.mSelectedIndex && Objects.equals(this.mItems, itemList.mItems)) {
            if (Boolean.valueOf(this.mOnSelectedDelegate == null).equals(Boolean.valueOf(itemList.mOnSelectedDelegate == null))) {
                if (Boolean.valueOf(this.mOnItemVisibilityChangedDelegate == null).equals(Boolean.valueOf(itemList.mOnItemVisibilityChangedDelegate == null)) && Objects.equals(this.mNoItemsMessage, itemList.mNoItemsMessage)) {
                    return true;
                }
            }
        }
        return false;
    }

    public List<Item> getItems() {
        List<Item> list = this.mItems;
        return list != null ? list : Collections.EMPTY_LIST;
    }

    public CarText getNoItemsMessage() {
        return this.mNoItemsMessage;
    }

    public OnItemVisibilityChangedDelegate getOnItemVisibilityChangedDelegate() {
        return this.mOnItemVisibilityChangedDelegate;
    }

    public OnSelectedDelegate getOnSelectedDelegate() {
        return this.mOnSelectedDelegate;
    }

    public int getSelectedIndex() {
        return this.mSelectedIndex;
    }

    public int hashCode() {
        return Objects.hash(Integer.valueOf(this.mSelectedIndex), this.mItems, Boolean.valueOf(this.mOnSelectedDelegate == null), Boolean.valueOf(this.mOnItemVisibilityChangedDelegate == null), this.mNoItemsMessage);
    }

    public Builder toBuilder() {
        return new Builder(this);
    }

    public String toString() {
        StringBuilder sb = new StringBuilder("[ items: ");
        List<Item> list = this.mItems;
        sb.append(list != null ? list.toString() : null);
        sb.append(", selected: ");
        return b2.r(sb, "]", this.mSelectedIndex);
    }

    private ItemList() {
        this.mSelectedIndex = 0;
        this.mItems = Collections.EMPTY_LIST;
        this.mNoItemsMessage = null;
        this.mOnSelectedDelegate = null;
        this.mOnItemVisibilityChangedDelegate = null;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public final ArrayList a;
        public int b;
        public OnSelectedDelegate c;
        public OnItemVisibilityChangedDelegate d;
        public CarText e;

        public Builder(ItemList itemList) {
            this.b = itemList.getSelectedIndex();
            this.c = itemList.getOnSelectedDelegate();
            this.d = itemList.getOnItemVisibilityChangedDelegate();
            this.e = itemList.getNoItemsMessage();
            this.a = new ArrayList(itemList.getItems());
        }

        public Builder addItem(Item item) {
            Objects.requireNonNull(item);
            this.a.add(item);
            return this;
        }

        public ItemList build() {
            if (this.c != null) {
                ArrayList arrayList = this.a;
                int size = arrayList.size();
                if (size == 0) {
                    my1.k("A selectable list cannot be empty");
                    return null;
                }
                if (this.b >= size) {
                    throw new IllegalStateException("The selected item index (" + this.b + ") is larger than the size of the list (" + size + ")");
                }
                int size2 = arrayList.size();
                int i = 0;
                while (i < size2) {
                    Object obj = arrayList.get(i);
                    i++;
                    Item item = (Item) obj;
                    if (ItemList.getOnClickDelegate(item) != null) {
                        my1.k("Items that belong to selectable lists can't have an onClickListener. Use the OnSelectedListener of the list instead");
                        return null;
                    }
                    if (ItemList.getToggle(item) != null) {
                        my1.k("Items that belong to selectable lists can't have a toggle");
                        return null;
                    }
                }
            }
            return new ItemList(this);
        }

        public Builder clearItems() {
            this.a.clear();
            return this;
        }

        public Builder setNoItemsMessage(CharSequence charSequence) {
            Objects.requireNonNull(charSequence);
            this.e = CarText.create(charSequence);
            return this;
        }

        public Builder setOnItemsVisibilityChangedDelegate(OnItemVisibilityChangedDelegate onItemVisibilityChangedDelegate) {
            this.d = onItemVisibilityChangedDelegate;
            return this;
        }

        public Builder setOnItemsVisibilityChangedListener(OnItemVisibilityChangedListener onItemVisibilityChangedListener) {
            this.d = OnItemVisibilityChangedDelegateImpl.create(onItemVisibilityChangedListener);
            return this;
        }

        public Builder setOnSelectedDelegate(OnSelectedDelegate onSelectedDelegate) {
            this.c = onSelectedDelegate;
            return this;
        }

        public Builder setOnSelectedListener(OnSelectedListener onSelectedListener) {
            this.c = OnSelectedDelegateImpl.create(onSelectedListener);
            return this;
        }

        public Builder setSelectedIndex(int i) {
            if (i >= 0) {
                this.b = i;
                return this;
            }
            jj1.h("The item index must be larger than or equal to 0");
            return null;
        }

        public Builder() {
            this.a = new ArrayList();
        }
    }
}
